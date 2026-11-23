# Documento Generale delle Specifiche di Progetto — Banca a Microservizi

## 1. Obiettivo e Architettura Generale
Il sistema simula un'infrastruttura bancaria composta da **2 microservizi** indipendenti sviluppati in **.NET**, ciascuno strutturato secondo lo schema a **5 progetti** (`Api`, `Business`, `ClientHttp`, `Repository`, `Shared`) e dotato del proprio database dedicato (senza vincoli di chiave esterna tra database diversi):

1. **Microservizio Conti**: gestisce l'anagrafica dei clienti e i relativi conti correnti (tutti i conti coinvolti nelle operazioni risiedono in questo dominio).
2. **Microservizio Transazioni**: gestisce l'inserimento, l'elaborazione e la consultazione dei bonifici.

---

## 2. Requisiti Funzionali

### 2.1 Microservizio Conti
* **Gestione Clienti**:
  * **Creazione cliente** con registrazione dei dati anagrafici: *Nome*, *Cognome*, *Codice Fiscale*, *Email*, *Telefono*.
* **Gestione Conti**:
  * **Apertura conto** associato a un cliente esistente, identificato da *IBAN* e dotato di un *Importo* (saldo).
  * **Chiusura conto** (variazione di stato / disabilitazione operativa del conto).
  * **Esposizione verifica sincrona (HTTP)**: endpoint dedicato a verificare che entrambi gli IBAN (origine e destinazione) esistano/siano operativi e che il conto di origine disponga del saldo sufficiente per l'importo richiesto.
  * **Elaborazione contabile asincrona (Kafka)**: ricezione della richiesta di esecuzione bonifico, nuova verifica effettiva della disponibilità sul conto di origine (per gestire eventuali operazioni concorrenti), addebito sul conto di origine e accredito sul conto di destinazione (oppure rifiuto se la disponibilità non è più sufficiente).

### 2.2 Microservizio Transazioni
* **Gestione Bonifici**:
  * **Creazione bonifico** con i seguenti dati: *IBAN origine*, *IBAN destinazione*, *Importo*, *Causale*, *Stato del bonifico*.
  * **Stati del bonifico**: `InElaborazione`, `Eseguito`, `Rifiutato`.
  * **Consultazione**:
    * **Storico movimenti per IBAN** (elenco dei bonifici in cui l'IBAN compare come origine o destinazione).
    * **Dettaglio singolo bonifico** (recupero delle informazioni complete e dello stato attuale di una specifica transazione).

---

## 3. Flusso di Comunicazione (Sincrono + Asincrono)

1. **Fase 1 — Validazione Sincrona (`ClientHttp`)**:
   * Alla richiesta di creazione di un bonifico, il *Microservizio Transazioni* interroga il *Microservizio Conti* tramite chiamate HTTP sincrone per verificare l'esistenza/validità di entrambi gli IBAN (origine e destinazione) e il pre-check della disponibilità dell'importo sul conto di origine.
   * Se il controllo fallisce, il bonifico non viene avviato (oppure viene rifiutato immediatamente).
2. **Fase 2 — Presa in carico e Invio Asincrono (`Kafka`)**:
   * Superato il controllo HTTP, *Transazioni* salva il bonifico nel proprio database con stato `InElaborazione` e pubblica un messaggio su Kafka verso *Conti* per richiedere l'esecuzione effettiva del trasferimento.
3. **Fase 3 — Addebito/Accredito ed Esito (`Kafka`)**:
   * *Conti* consuma il messaggio da Kafka, ricontrolla la disponibilità reale sul conto di origine ed esegue l'addebito/accredito (se valido) oppure respinge l'operazione (se il saldo non è più sufficiente).
   * *Conti* notifica l'esito dell'elaborazione a *Transazioni* (tramite evento di risposta su Kafka), che aggiorna lo stato definitivo del bonifico a `Eseguito` oppure `Rifiutato`.

---

## 4. Vincoli Tecnici, Stack e Consegna
* **Ambiente di sviluppo**: Visual Studio 2026 su Windows con Docker Desktop.
* **Architettura a 5 progetti per microservizio**: `Api`, `Business`, `ClientHttp`, `Repository`, `Shared`.
* **Persistenza dati**: Entity Framework Core senza Migrations e senza script `*.sql`; creazione e gestione diretta dei due database tramite **Adminer** in Docker Compose (usando lo stesso DBMS dell'esempio del professore).
* **Librerie e Pacchetti NuGet**:
  * Utilizzo della libreria Kafka del professore (`Utility.Kafka`).
  * Distribuzione dei pacchetti `ClientHttp`, `Shared` e `Utility.Kafka` tramite **pacchetti NuGet** (vietato il riferimento diretto a file `.dll`).
* **Infrastruttura Docker**: file `docker-compose.yml` per avviare in locale microservizi, database, Kafka/Zookeeper e Adminer senza modifiche manuali.
* **GitHub & CI/CD (Funzionalità facoltative)**:
  * Unico repository GitHub contenente l'intero progetto.
  * GitHub Actions per la creazione e pubblicazione automatica dei pacchetti NuGet e delle immagini Docker su GitHub Packages / GHCR.
  * Riferimento nel `docker-compose.yml` alle immagini Docker pubblicate su GitHub.
  * *Escluso*: autenticazione/autorizzazione e Kubernetes.

---

## 5. Scomposizione del Progetto in Sottomoduli

1. **Modulo 1 — Infrastruttura, Database (via Adminer) e Docker Compose Base**: definizione della struttura del repository unico, schema delle tabelle da creare su Adminer per i due database (`Conti` e `Transazioni`) e `docker-compose.yml` con DB, Adminer e Kafka.
2. **Modulo 2 — Librerie Condivise e Pacchetti NuGet**: configurazione della libreria `Utility.Kafka` e definizione dei progetti `Shared` e `ClientHttp` dei due microservizi con relative pipeline NuGet.
3. **Modulo 3 — Microservizio Conti (Core API & HTTP Sync)**: implementazione dei 5 layer (`Repository`, `Business`, `Api`, `Shared`, `ClientHttp`) per clienti, apertura/chiusura conti ed endpoint di verifica sincrona.
4. **Modulo 4 — Microservizio Transazioni (Core API & HTTP Sync)**: implementazione dei 5 layer per creazione bonifico (con chiamata HTTP a *Conti* e stato `InElaborazione`), storico movimenti per IBAN e dettaglio singolo bonifico.
5. **Modulo 5 — Integrazione Asincrona Kafka (Flusso Completo Bonifico)**: implementazione di Producer, Consumer e MessageHandler su *Transazioni* e *Conti* per l'addebito/accredito effettivo e l'aggiornamento finale dello stato (`Eseguito` / `Rifiutato`).
6. **Modulo 6 — GitHub Actions & Containerizzazione Finale**: Dockerfile dei due microservizi, workflow CI/CD su GitHub per build/push di NuGet e immagini Docker, e verifica end-to-end del `docker-compose.yml` finale.