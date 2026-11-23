# Modulo 3 — Microservizio Conti (Core API & HTTP Sync)

## 1. Obiettivo del Modulo

Definire l'architettura interna a 5 progetti, le regole di dominio, gli endpoint REST e il client HTTP tipizzato del **Microservizio Conti** (`banca-conti`), responsabile della gestione anagrafica dei clienti, dell'apertura e consultazione dei conti correnti e della validazione sincrona pre-bonifico.

## 2. Struttura a 5 Progetti (`Banca.Conti`)

La solution `Banca.Conti.sln` è articolata nei 5 layer previsti dalle specifiche del corso:

1. **`Banca.Conti.Repository`**:

   * Contiene `ContiDbContext` (Entity Framework Core su SQL Server, database `BancaContiDb`, senza Migrations).

   * Contiene le entità di persistenza `Cliente` e `Conto` mappate sulle tabelle definite nel Modulo 1 e l'interfaccia/implementazione del layer `IRepository` / `Repository`.

2. **`Banca.Conti.Business`**:

   * Contiene le interfacce (`IBusiness`) e le classi di logica applicativa per la gestione di clienti, apertura/consultazione conti e validazione sincrona dei bonifici.

   * Referenzia `Banca.Conti.Repository` e il pacchetto NuGet `Banca.Conti.Shared`.

3. **`Banca.Conti.Api`**:

   * Espone i controller REST (`ClientiController`, `ContiController`), la configurazione della Dependency Injection in `Program.cs`, Swagger UI e i file `appsettings.json` / `Dockerfile`.

   * Referenzia `Banca.Conti.Business` e il pacchetto NuGet `Banca.Conti.Shared`.

4. **`Banca.Conti.Shared`** *(pacchetto NuGet, definito nel Modulo 2)*:

   * Contiene i DTO di richiesta/risposta per Clienti, Conti e Verifica Bonifico.

5. **`Banca.Conti.ClientHttp`** *(pacchetto NuGet, definito nel Modulo 2)*:

   * Espone `IContiClient` e `ContiClientHttp` per consentire al *Microservizio Transazioni* di invocare in modo sincrono l'endpoint di verifica bonifico.

## 3. Regole di Dominio e Validazioni

### 3.1 Gestione Clienti

* **Univocità**: il `CodiceFiscale` è chiave primaria e identificativo univoco del cliente; non è ammessa la creazione di due clienti con lo stesso codice fiscale.

* **Campi obbligatori**: `CodiceFiscale`, `Nome`, `Cognome`, `Email`, `Telefono`.

### 3.2 Gestione Conti

* **Prerequisito intestatario**: per aprire un nuovo conto corrente è obbligatorio fornire un `CodiceFiscaleCliente` già registrato nella tabella `Clienti`.

* **Univocità**: l'`Iban` è chiave primaria e identificativo univoco del conto; non sono ammessi IBAN duplicati.

* **Saldo iniziale**: all'apertura del conto l'`Importo` (saldo iniziale) viene passato esplicitamente nella richiesta e deve essere strettamente maggiore di zero (`Importo > 0`).

### 3.3 Verifica Sincrona Pre-Bonifico

In un'unica operazione sincrona invocata tramite `POST` prima di avviare un bonifico, il sistema verifica nell'ordine:

1. Che `IbanOrigine` esista nel database.

2. Che `IbanDestinazione` esista nel database (e sia diverso da `IbanOrigine`).

3. Che l'importo richiesto sia maggiore di zero (`Importo > 0`) e che il conto di origine disponga di fondi sufficienti (`ContoOrigine.Importo >= ImportoRichiesto`).

## 4. Specifiche degli Endpoint REST (`Banca.Conti.Api`)

### 4.1 Controller Clienti (`/api/clienti`)

| Metodo | Endpoint | Descrizione | Request / Parametri | Risposte HTTP |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/clienti` | Registra un nuovo cliente nel sistema | Body JSON: `CodiceFiscale`, `Nome`, `Cognome`, `Email`, `Telefono` | `201 Created`, `400 Bad Request`, `409 Conflict` |
| `GET` | `/api/clienti/{codiceFiscale}` | Restituisce i dati anagrafici di un singolo cliente | Route param: `codiceFiscale` | `200 OK`, `404 Not Found` |

### 4.2 Controller Conti (`/api/conti`)

| Metodo | Endpoint | Descrizione | Request / Parametri | Risposte HTTP |
| :--- | :--- | :--- | :--- | :--- |
| `POST` | `/api/conti` | Apre un nuovo conto corrente per un cliente esistente | Body JSON: `Iban`, `Importo` (`> 0`), `CodiceFiscaleCliente` | `201 Created`, `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| `GET` | `/api/conti/{iban}` | Restituisce i dettagli e il saldo attuale del conto | Route param: `iban` | `200 OK`, `404 Not Found` |
| `POST` | `/api/conti/verifica-bonifico` | Verifica sincrona pre-bonifico (esistenza origine/destinazione e copertura saldo) | Body JSON: `IbanOrigine`, `IbanDestinazione`, `Importo` | `200 OK` (con DTO esito `Valido` / `MotivoRifiuto`), `400 Bad Request` |

## 5. Specifiche del Client HTTP (`Banca.Conti.ClientHttp`)

* **Interfaccia `IContiClient`**:
  * Espone il metodo asincrono `Task<VerificaBonificoResponseDto> VerificaBonificoAsync(VerificaBonificoRequestDto request)`.
* **Implementazione `ContiClientHttp`**:
  * Utilizza `HttpClient` (configurato tramite `IHttpClientFactory` e `BancaContiClientOptions`) per inviare una `POST` a `/api/conti/verifica-bonifico` e deserializzare la risposta.
  * Configurato con timeout breve per evitare il blocco del microservizio chiamante (*Transazioni*) in caso di rallentamenti.

## 6. Criteri di Verifica del Modulo 3

* I 5 progetti della solution `Banca.Conti` compilano senza errori e rispettano la separazione dei layer.
* Tramite Swagger UI è possibile creare un cliente, aprire un conto associato al cliente, consultare entrambi ed eseguire la chiamata `POST /api/conti/verifica-bonifico` verificando sia i casi validi sia i casi di rifiuto (IBAN inesistente o saldo insufficiente).
* Il pacchetto NuGet `Banca.Conti.ClientHttp` espone correttamente `IContiClient` e `ContiClientHttp`.