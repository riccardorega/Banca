# Modulo 4 — Microservizio Transazioni (Core API & HTTP Sync)

## 1. Obiettivo del Modulo

Definire l'architettura interna, le regole di dominio, gli endpoint REST, l'integrazione sincrona tramite `Banca.Conti.ClientHttp` e la persistenza atomica (*Transactional Outbox*) del **Microservizio Transazioni** (`banca-transazioni`), responsabile della validazione pre-bonifico, della presa in carico dei bonifici in stato `InElaborazione` e della consultazione dei dettagli delle singole transazioni.

## 2. Struttura dei Progetti (`Banca.Transazioni`)

La solution `Banca.Transazioni.sln` è articolata nei seguenti layer (in accordo con il Modulo 2, non viene creato `Banca.Transazioni.ClientHttp` poiché nessun altro microservizio invoca *Transazioni* via HTTP):

1. **`Banca.Transazioni.Repository`**:
   * Contiene `TransazioniDbContext` (Entity Framework Core su SQL Server, database `BancaTransazioniDb`, senza Migrations).
   * Contiene le entità di persistenza `Bonifico` e `TransactionalOutboxRecord` mappate sulle tabelle definite nel Modulo 1 e l'interfaccia/implementazione del layer `ITransazioniRepository` / `TransazioniRepository`, inclusa la gestione della transazione locale atomica (`BeginTransactionAsync`).

2. **`Banca.Transazioni.Business`**:
   * Contiene le interfacce (`IBonificiBusiness`) e le classi di logica applicativa per la validazione dei dati, l'invocazione del client HTTP verso *Conti*, la generazione dell'`Id` (`Guid`) del bonifico e il salvataggio atomico di bonifico ed evento outbox.
   * Referenzia `Banca.Transazioni.Repository` e i pacchetti NuGet `Banca.Transazioni.Shared`, `Banca.Conti.Shared` e `Banca.Conti.ClientHttp`.

3. **`Banca.Transazioni.Api`**:
   * Espone il controller REST (`BonificiController`), la configurazione della Dependency Injection in `Program.cs` (inclusa la policy di resilienza HTTP), Swagger UI e i file `appsettings.json` / `Dockerfile`.
   * Referenzia `Banca.Transazioni.Business` e il pacchetto NuGet `Banca.Transazioni.Shared`.

4. **`Banca.Transazioni.Shared`** *(pacchetto NuGet, definito nel Modulo 2)*:
   * Contiene i DTO di richiesta/risposta per i bonifici e il contratto dell'evento Kafka `RichiestaEsecuzioneBonificoEvent` serializzato nella tabella `TransactionalOutbox`.

## 3. Regole di Dominio e Flusso di Validazione Sincrona

### 3.1 Validazione Formale Iniziale

Alla ricezione di una richiesta di bonifico, prima di effettuare chiamate di rete, il layer `Business` verifica:

* Che `IbanOrigine`, `IbanDestinazione` e `Causale` siano valorizzati e non vuoti.
* Che `IbanOrigine` e `IbanDestinazione` siano diversi tra loro.
* Che `Importo` sia strettamente maggiore di zero (`Importo > 0`).

### 3.2 Verifica Sincrona tramite `IContiClient` (Doppia Chiamata `GET`)

Poiché il pacchetto `Banca.Conti.ClientHttp` espone il metodo di lettura per singolo IBAN (`GetContoByIbanAsync(string iban)`), il layer `Business` esegue due interrogazioni HTTP verso il *Microservizio Conti*:

1. **Verifica Conto Ordinante (`IbanOrigine`)**:
   * Recupera i dati del conto di origine; se inesistente (`404 Not Found`), rifiuta immediatamente la richiesta.
   * Verifica che lo stato operativo del conto sia `Attivo`.
   * Verifica la copertura del saldo (`ContoOrigine.Importo >= ImportoRichiesto`).
2. **Verifica Conto Beneficiario (`IbanDestinazione`)**:
   * Recupera i dati del conto di destinazione; se inesistente (`404 Not Found`), rifiuta immediatamente la richiesta.
   * Verifica che lo stato operativo del conto sia `Attivo`.

**Gestione degli esiti della verifica:**

* **Verifica fallita** (IBAN inesistente, conto `Chiuso` o saldo insufficiente): il microservizio **rifiuta subito la richiesta** restituendo `400 Bad Request` (o `404 Not Found` se uno degli IBAN non esiste) con il dettaglio del motivo, **senza scrivere alcun record** su `BancaTransazioniDb`.
* **Errore di comunicazione / Timeout verso *Conti***: se le chiamate HTTP falliscono dopo i ritentativi configurati, il microservizio restituisce `503 Service Unavailable`.

### 3.3 Persistenza Atomica (`Transactional Outbox`)

Superata la verifica sincrona:

1. Viene generato lato codice l'identificativo univoco del bonifico `Id` di tipo `Guid` (`uniqueidentifier`), che fungerà anche da chiave di idempotenza nel flusso Kafka (Modulo 5).
2. All'interno di un'unica transazione locale SQL Server (`BancaTransazioniDb`), il layer `Repository` inserisce contestualmente:
   * Il record nella tabella `Bonifici` con `Stato = "InElaborazione"`.
   * Il record nella tabella `TransactionalOutbox` con `Tabella = "Bonifici"`, `RecordId = bonifico.Id.ToString()` e `Messaggio` contenente il payload JSON dell'evento `RichiestaEsecuzioneBonificoEvent`.
3. Se il commit della transazione ha successo, l'API risponde immediatamente `202 Accepted` (o `201 Created`) con il riepilogo del bonifico in stato `InElaborazione`.

## 4. Specifiche degli Endpoint REST (`Banca.Transazioni.Api`)

### 4.1 Controller Bonifici (`/api/bonifici`)

| Metodo | Endpoint | Descrizione | Request / Parametri | Risposte HTTP |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/bonifici` | Valida via HTTP i conti coinvolti, registra il bonifico in stato `InElaborazione` e accoda l'evento in `TransactionalOutbox` | Body JSON: `IbanOrigine`, `IbanDestinazione`, `Importo`, `Causale` | `201 Created` / `202 Accepted`, `400 Bad Request`, `404 Not Found`, `503 Service Unavailable` |
| `GET` | `/api/bonifici/{id}` | Restituisce i dettagli completi e lo stato attuale (`InElaborazione`, `Eseguito`, `Rifiutato`) di un singolo bonifico | Route param: `id` (`Guid`) | `200 OK`, `404 Not Found` |

## 5. Configurazione Resilienza Client HTTP (`Program.cs`)

La registrazione del Typed Client `IContiClient` tramite `IHttpClientFactory` in `Banca.Transazioni.Api` adotta una policy di resilienza leggera per evitare il blocco dei thread in caso di rallentamenti del *Microservizio Conti*:

* **Timeout per singolo tentativo**: breve (es. `2-3 secondi`) per interrompere rapidamente le chiamate bloccate.
* **Retry Policy**: massimo `2` ritentativi automatici con breve backoff su errori transitori di rete (`HttpRequestException`, timeout o HTTP `5xx` / `408`).
* **Timeout complessivo**: limite massimo totale (es. `6-8 secondi`) comprensivo dei ritentativi, oltre il quale viene sollevata un'eccezione gestita dal middleware/controller per restituire `503 Service Unavailable` senza uso di Circuit Breaker.

## 6. Criteri di Verifica del Modulo 4

* I progetti della solution `Banca.Transazioni` compilano senza errori referenziando i pacchetti NuGet `Banca.Conti.Shared`, `Banca.Conti.ClientHttp` e `Utility.Kafka.2025`.
* Tramite Swagger UI, inviando `POST /api/bonifici` con IBAN inesistente, conto chiuso o saldo insufficiente, la richiesta viene rifiutata immediatamente senza inserire record in `Bonifici` né in `TransactionalOutbox`.
* Inviando `POST /api/bonifici` con dati validi, vengono creati atomicamente su `BancaTransazioniDb` sia il record in `Bonifici` (`Stato = "InElaborazione"`) sia il relativo payload JSON in `TransactionalOutbox`, ed è possibile consultare il bonifico tramite `GET /api/bonifici/{id}`.
* Spegnendo il *Microservizio Conti*, la chiamata `POST /api/bonifici` risponde entro pochi secondi con `503 Service Unavailable` senza bloccare il servizio.