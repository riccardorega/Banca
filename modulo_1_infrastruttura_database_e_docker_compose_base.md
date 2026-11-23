# Modulo 1 — Infrastruttura, Database (via Adminer) e Docker Compose Base

## 1. Obiettivo del Modulo

Definire la struttura fisica del repository unico su GitHub, lo schema relazionale dei due database isolati (`BancaContiDb` e `BancaTransazioniDb`) da creare manualmente tramite **Adminer** su **SQL Server**, e la configurazione dell'infrastruttura Docker di base (SQL Server, Adminer, Zookeeper e Kafka).

## 2. Struttura del Repository Unico

Il repository GitHub è organizzato nelle tre macro-directory principali ispirate all'esempio del corso (`docker/`, `librerie/`, `microservizi/`):

```
banca-microservizi/
├── .github/
│   └── workflows/                  <-- Pipeline GitHub Actions (Modulo 6)
├── docker/
│   ├── docker-compose.yml          <-- Infrastruttura base + Microservizi
│   ├── docker-compose.override.yml <-- Override porte e certificati locali
│   └── config/                     <-- File appsettings esterni per i container
├── librerie/
│   └── Utility.Kafka.2025/         <-- Libreria Kafka del docente
└── microservizi/
    ├── banca-conti/                <-- Solution Banca.Conti (5 progetti)
    │   ├── Banca.Conti.Api/
    │   ├── Banca.Conti.Business/
    │   ├── Banca.Conti.ClientHttp/
    │   ├── Banca.Conti.Repository/
    │   └── Banca.Conti.Shared/
    └── banca-transazioni/          <-- Solution Banca.Transazioni (5 progetti)
        ├── Banca.Transazioni.Api/
        ├── Banca.Transazioni.Business/
        ├── Banca.Transazioni.ClientHttp/
        ├── Banca.Transazioni.Repository/
        └── Banca.Transazioni.Shared/

```

## 3. Specifiche Database e Tabelle (SQL Server via Adminer)

Non vengono utilizzate Migrations di Entity Framework Core né file `.sql`: i due database e le rispettive tabelle vengono creati e gestiti direttamente tramite l'interfaccia web di **Adminer** su un'unica istanza containerizzata di **SQL Server**.

### 3.1 Database 1: `BancaContiDb` (Microservizio Conti)

#### Tabella `Clienti`

| Colonna | Tipo SQL Server | Vincoli | Descrizione | 
| ----- | ----- | ----- | ----- | 
| `CodiceFiscale` | `nvarchar(16)` | **PK**, `NOT NULL` | Identificativo univoco del cliente | 
| `Nome` | `nvarchar(100)` | `NOT NULL` | Nome del cliente | 
| `Cognome` | `nvarchar(100)` | `NOT NULL` | Cognome del cliente | 
| `Email` | `nvarchar(150)` | `NOT NULL` | Indirizzo email | 
| `Telefono` | `nvarchar(30)` | `NOT NULL` | Recapito telefonico | 

#### Tabella `Conti`

| Colonna | Tipo SQL Server | Vincoli | Descrizione | 
| ----- | ----- | ----- | ----- | 
| `Iban` | `nvarchar(27)` | **PK**, `NOT NULL` | Codice IBAN univoco del conto corrente | 
| `Importo` | `decimal(18,2)` | `NOT NULL`, `CHECK (Importo > 0)` | Saldo disponibile sul conto (deve essere $>= 0$) | 
| `Stato` | `nvarchar(20)` | `NOT NULL` | Stato operativo del conto (`Attivo`, `Chiuso`) | 
| `CodiceFiscaleCliente` | `nvarchar(16)` | **FK** -> `Clienti(CodiceFiscale)`, `NOT NULL` | Riferimento al cliente intestatario | 

### 3.2 Database 2: `BancaTransazioniDb` (Microservizio Transazioni)

*Nota architetturale: non esistono vincoli di chiave esterna (Foreign Key) verso `BancaContiDb`; gli IBAN sono memorizzati come riferimenti logici.*

#### Tabella `Bonifici`

| Colonna | Tipo SQL Server | Vincoli | Descrizione | 
| ----- | ----- | ----- | ----- | 
| `Id` | `int` (o `uniqueidentifier`) | **PK**, `IDENTITY(1,1)` / `NOT NULL` | Identificativo univoco del bonifico | 
| `IbanOrigine` | `nvarchar(27)` | `NOT NULL` | IBAN del conto ordinante | 
| `IbanDestinazione` | `nvarchar(27)` | `NOT NULL` | IBAN del conto beneficiario | 
| `Importo` | `decimal(18,2)` | `NOT NULL`, `CHECK (Importo > 0)` | Somma trasferita (deve essere $> 0$) | 
| `Causale` | `nvarchar(255)` | `NOT NULL` | Descrizione / causale del bonifico | 
| `Stato` | `nvarchar(20)` | `NOT NULL` | Stato della transazione (`InElaborazione`, `Eseguito`, `Rifiutato`) | 

#### Tabella `TransactionalOutbox`

Tabella di appoggio utilizzata dal producer Kafka (secondo il pattern `AbstractProducerServiceWithSubscription` della libreria del docente) per garantire l'invio asincrono affidabile dei messaggi verso il *Microservizio Conti*.

| Colonna | Tipo SQL Server | Vincoli | Descrizione | 
| ----- | ----- | ----- | ----- | 
| `Id` | `bigint` | **PK**, `IDENTITY(1,1)` | Identificativo progressivo del record outbox | 
| `Tabella` | `nvarchar(100)` | `NOT NULL` | Nome della tabella/entità di origine (`Bonifici`) | 
| `RecordId` | `nvarchar(100)` | `NOT NULL` | Identificativo del bonifico associato | 
| `Messaggio` | `nvarchar(max)` | `NOT NULL` | Payload JSON serializzato dell'evento Kafka | 

## 4. Infrastruttura Docker Compose Base (`docker/docker-compose.yml`)

Nella fase di sviluppo iniziale, il file `docker-compose.yml` avvia i servizi infrastrutturali condivisi su una rete Docker dedicata (`banca-network`):

1. **`sqlserver`** (`mcr.microsoft.com/mssql/server:2022-latest`):

   * Porta esposta: `1433:1433`

   * Volume persistente per mantenere i database `BancaContiDb` e `BancaTransazioniDb` tra i riavvii.

2. **`adminer`** (`adminer:latest`):

   * Porta esposta: `8080:8080`

   * Interfaccia web accessibile su `http://localhost:8080` per connettersi a `sqlserver` e creare database e tabelle.

3. **`zookeeper`** (`confluentinc/cp-zookeeper:7.5.0`):

   * Porta interna: `2181`

4. **`kafka`** (`confluentinc/cp-kafka:7.5.0`):

   * Porte esposte: `9092:9092` (per connessione da Visual Studio su host Windows) e listener interno `29092` (per comunicazione tra container).

## 5. Criteri di Verifica del Modulo 1

* La struttura delle cartelle locali rispecchia l'albero definito al punto 2.

* I container `sqlserver`, `adminer`, `zookeeper` e `kafka` si avviano correttamente tramite `docker compose up -d`.

* Tramite Adminer (`http://localhost:8080`) sono stati creati i due database `BancaContiDb` e `BancaTransazioniDb` con le tabelle e i vincoli PK, FK e `CHECK (Importo > 0)` specificati al punto 3.