# Modulo 2 — Librerie Condivise e Pacchetti NuGet

## 1. Obiettivo del Modulo

Definire la struttura, le responsabilità e la configurazione dei pacchetti NuGet condivisi tra i microservizi, garantendo l'assenza totale di riferimenti diretti a file `.dll` o `ProjectReference` tra domini diversi, come richiesto da `requisiti.txt`.

## 2. Vincoli Tecnici Generali

* **Target Framework**: `.NET 9.0` (`net9.0`) per tutti i progetti delle librerie e dei microservizi.

* **Distribuzione tramite Pacchetti NuGet**: ogni libreria condivisa viene pacchettizzata come `.nupkg` (versione iniziale `1.0.0` per i progetti `Banca.*`) e consumata tramite `<PackageReference>`.

* **Feed NuGet (`NuGet.config`)**: configurazione nei microservizi per risolvere i pacchetti sia da `nuget.org` sia dal feed **GitHub Packages** del repository unico (`https://nuget.pkg.github.com/<USERNAME>/index.json`), utilizzando le variabili/Secrets `USERNAME` e `PAT` (con eventuale supporto alla cartella locale `.nupkgs` in fase di test pre-push, come in `albero.txt`).

## 3. Libreria Infrastrutturale: `Utility.Kafka.2025`

* **Collocazione**: `librerie/Utility.Kafka.2025/` (già presente nel repository, ripresa dall'esempio del docente in `albero.txt`).

* **Ruolo**: fornisce le astrazioni e le implementazioni per Producer, Consumer, AdminClient, `OperationMessage<T>`, `AbstractProducerServiceWithSubscription` (per il pattern *Transactional Outbox*) e `ConsumerService`.

* **Pacchettizzazione**: viene pubblicata come pacchetto NuGet (`Utility.Kafka.2025`) su GitHub Packages affinché entrambi i microservizi (`Banca.Conti` e `Banca.Transazioni`) possano referenziarla tramite NuGet.

## 4. Pacchetti del Dominio Conti (`banca-conti`)

### 4.1 `Banca.Conti.Shared` (Class Library — Pacchetto NuGet)

Contiene esclusivamente i contratti dati (DTO) esposti dal microservizio *Conti* e consumati sia internamente che da *Transazioni*:

* **DTO Clienti**: modelli per la creazione e lettura dell'anagrafica cliente (`CodiceFiscale`, `Nome`, `Cognome`, `Email`, `Telefono`).

* **DTO Conti**: modelli per apertura conto (`Iban`, `Importo`, `CodiceFiscaleCliente`), chiusura conto e lettura stato/saldo.

* **DTO Verifica Sincrona HTTP**: modelli di richiesta/risposta per la validazione pre-bonifico (verifica esistenza e stato `Attivo` di `IbanOrigine` e `IbanDestinazione` e controllo disponibilità importo sul conto ordinante).

* **Contratti Messaggi Kafka (Esito Elaborazione)**: modello dell'evento pubblicato da *Conti* verso *Transazioni* per comunicare l'esito definitivo del bonifico (`Eseguito` o `Rifiutato` con motivazione).

### 4.2 `Banca.Conti.ClientHttp` (Class Library — Pacchetto NuGet)

Incapsula il **Typed HttpClient** per invocare in modo sincrono le API di *Conti* (strutturato secondo il pattern `ClientHttp` di `albero.txt`):

* `Abstraction/IContiClient.cs`: interfaccia che espone il contratto per la verifica sincrona dei conti e della disponibilità fondi.

* `ContiClientHttp.cs`: implementazione concreta che utilizza `HttpClient` e i DTO di `Banca.Conti.Shared`.

* `DependencyInjection/BancaContiClientOptions.cs` e `BancaContiClientExtensions.cs`: classi di supporto per la configurazione dell'URL base (`appsettings.json`) e la registrazione nel container DI tramite `AddHttpClient`.

* *Dipendenze NuGet*: referenzia `Banca.Conti.Shared` tramite pacchetto NuGet.

## 5. Pacchetti del Dominio Transazioni (`banca-transazioni`)

In accordo con le scelte architetturali, per *Transazioni* non viene realizzato il progetto `ClientHttp` in quanto nessun altro microservizio effettua chiamate HTTP sincrone verso di esso.

### 5.1 `Banca.Transazioni.Shared` (Class Library — Pacchetto NuGet)

Contiene i contratti dati (DTO) dei bonifici e i contratti dei messaggi asincroni prodotti verso *Conti* (seguendo il modello di `Unipr.Pagamenti.Shared` in `albero.txt`):

* **DTO Bonifici**: modelli per la richiesta di creazione bonifico (`IbanOrigine`, `IbanDestinazione`, `Importo`, `Causale`) e per la lettura dello storico movimenti / dettaglio singolo bonifico (incluso `Id` e `Stato`).

* **Contratti Messaggi Kafka (Richiesta Esecuzione Bonifico)**: modello dell'evento serializzato nella tabella `TransactionalOutbox` e pubblicato su Kafka da *Transazioni* verso *Conti* per richiedere l'addebito/accredito effettivo.

## 6. Matrice delle Dipendenze NuGet tra Microservizi

| Microservizio | Pacchetti NuGet Consumati | Pacchetti NuGet Prodotti | 
| ----- | ----- | ----- | 
| **`banca-conti`** | `Utility.Kafka.2025`, `Banca.Transazioni.Shared` | `Banca.Conti.Shared`, `Banca.Conti.ClientHttp` | 
| **`banca-transazioni`** | `Utility.Kafka.2025`, `Banca.Conti.Shared`, `Banca.Conti.ClientHttp` | `Banca.Transazioni.Shared` | 

## 7. Criteri di Verifica del Modulo 2

* Tutti i `.csproj` delle librerie (`Utility.Kafka.2025`, `Banca.Conti.Shared`, `Banca.Conti.ClientHttp`, `Banca.Transazioni.Shared`) hanno `<TargetFramework>net9.0</TargetFramework>` e metadati NuGet configurati (`PackageId`, `Version`).

* Nessun progetto referenzia file `.dll` locali; ogni dipendenza tra domini diversi passa esclusivamente da `<PackageReference>`.

* I file `NuGet.config` nelle solution `banca-conti` e `banca-transazioni` risolvono correttamente i pacchetti configurati.