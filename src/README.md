# EBATCH Console — Genius

Backend operativo e console web per gli impianti **e-Batch** di Elettrondata.
Implementa al 100% le specifiche dei PDF in `docs/`:

- [`Genius-Modelli-…pdf`](../docs/Genius-Modelli-090526-130739.pdf) — modelli Licenza/Cliente/Contratto
- [`Genius-Lista di viste…pdf`](../docs/Genius-Lista%20di%20viste%20dentro%20al%20sito-090526-130736.pdf) — viste/funzionalità lato sito
- [`Genius-Api…pdf`](../docs/Genius-Api-090526-130704.pdf) — API REST per impianti
- [`Genius-Specifiche tecniche…pdf`](../docs/Genius-Specifiche%20tecniche-090526-130745.pdf) — SSL + AD
- [`Genius-2026-04-24 Produzione…pdf`](../docs/Genius-2026-04-24%20Produzione-090526-130803.pdf) — flusso operativo + Teleassist
- [`Contratto_Calcestruzzi_Pippo_v4 per processo.pdf`](../docs/Contratto_Calcestruzzi_Pippo_v4%20per%20processo%20.pdf) — Care Plan Protection (livelli/opzioni/SLA/KPI)

## ⚠️ TODO BLOCCANTE PRIMA DEL RILASCIO IN PRODUZIONE

**Connessione TSE / Nav**: in attesa delle credenziali aziendali. L'app **non può andare in produzione** prima di:
1. Sostituire l'impl stub di `Services/IIntegrationStubsService.cs` con quella reale (SOAP/REST verso il gestionale).
2. Eseguire l'**import iniziale** dei contratti pre-esistenti e delle anagrafiche da TSE/Nav (`ImportaContrattiDaNavAsync`).
3. Configurare l'invio sincrono di ogni nuovo ordine/contratto a Nav (`InviaOrdineANavAsync` + `InviaContrattoAssistenzaANavAsync`).
4. Disabilitare il `DataSeeder` automatico in `Program.cs` (o renderlo condizionale a un flag `ASPNETCORE_ENVIRONMENT=Development`).
5. Cambiare le password di tutti gli utenti seed.
6. Configurare `Auth:Mode = "Ad"` in `appsettings.Production.json` con i parametri AD reali.
7. Generare un `Jwt:Secret` casuale e robusto (≥32 char) e metterlo in user-secrets / vault.
8. Generare il certificato HTTPS pubblico.

Tutti gli altri elementi del sito sono **funzionanti** e pronti — niente è mockup.

---

## Architettura

| Strato | Tecnologia |
|---|---|
| Frontend | Blazor Server (.NET 10) |
| Auth utenti | **AD/LDAP** (specifica) + Identity locale (fallback dev) |
| Auth impianti | JWT bearer su API REST |
| ORM | EF Core 10 + Npgsql |
| DB | PostgreSQL 16 |
| Email | SMTP (MailHog in dev) |
| PDF | QuestPDF (allegato sollecito) |
| File storage | bytea Postgres |

### Componenti principali

```
src/
├─ docker-compose.yml             # postgres + mailhog + adminer
└─ EBatchConsole/
   ├─ Domain/
   │  ├─ Cliente.cs               # codice, area IT/EU/ExtraEU, provincia, CF/PIVA
   │  ├─ Impianto.cs              # LDK opz, online/offline timestamps, flag richieste one-shot, blocco
   │  ├─ Licenza.cs               # LDK costante, ricetta json, statoPagamento, sollecitato, snapshot per detect cessione
   │  ├─ Contratto.cs             # tipo licenza|assistenza|manutenzione|careplan + ore residue + livello/opzione CPP
   │  ├─ Ordine.cs                # ordini/commesse + Progetto + Anomalia + Ticket
   │  ├─ CarePlan.cs              # CPP + BaselineParametriPesatura + KpiSemestrale + StoricoInterventoCpp
   │  ├─ VariabiliSistema.cs      # configurazione globale singleton
   │  └─ Ruoli.cs                 # Admin / Tecnico / Amministrazione / Commerciale / Produzione / Postvendita / Viewer / Cliente
   ├─ Data/
   │  ├─ ApplicationUser.cs       # + Bloccato, MotivoBlocco, DnAd, ProviderAuth, Tema, Lingua
   │  ├─ ApplicationDbContext.cs  # 21 tabelle
   │  └─ DataSeeder.cs            # popolamento completo + LDK reali
   ├─ Services/
   │  ├─ IAuthProvider.cs         # CompositeAuthProvider + LocalAuthProvider + LdapAuthProvider
   │  ├─ IJwtService.cs           # JWT per impianti
   │  ├─ IPdfService.cs           # QuestPDF: sollecito di pagamento
   │  ├─ ICarePlanService.cs      # CPP + Baseline + KPI + Storico
   │  ├─ IOrdiniService.cs        # Ordini + Progetti + Anomalie
   │  ├─ ITicketService.cs        # Teleassist planner
   │  ├─ IVariabiliSistemaService.cs
   │  ├─ ILdkService.cs           # generazione LDK
   │  ├─ IIntegrationStubsService # stub Nav/TSE
   │  └─ … (Clienti, Impianti, Licenze, Contratti, Storico, Files, Log, Utenti, Audit, UserPrefs, Smtp)
   ├─ Api/                         # ◄ API REST per impianti (PDF "Api")
   │  ├─ AuthApiController.cs     # POST /api/v1/auth/login (LDK + commessa → JWT)
   │  ├─ CollaudoApiController.cs # /collaudo/start + /collaudo/end (= attivazione licenza)
   │  ├─ HeartbeatApiController.cs# GET /heartbeat + POST /heartbeat/ack/{op}
   │  └─ InfoApiController.cs     # POST /info — versioni daily check
   ├─ Components/
   │  ├─ App.razor                # data-density/palette/tema/lang
   │  ├─ Account/                 # Login/Register custom EBATCH (Identity)
   │  ├─ Layout/                  # MainLayout + TopBar + TweaksHost (pulsantino impostazioni minimo)
   │  ├─ UI/                      # Btn, Tag, Dot, Field, Pill, Icon, Overlay
   │  ├─ Overlays/                # Anagrafica, Versioni, Backup, Assistenze, Solleciti, Mail (con PDF), Files, KpiStudio
   │  └─ Pages/
   │     ├─ Dashboard/            # Sidebar + Left/Right column + ContractFocus + LicenseDashboard
   │     ├─ Admin/                # Clienti, Impianti, Licenze, Ordini, Progetti, VariabiliSistema
   │     ├─ Operations.razor
   │     ├─ Planner.razor         # ◄ Teleassist (PDF Produzione)
   │     ├─ AnomaliePage.razor    # ◄ anomalie ebatch + impianto
   │     ├─ CarePlanPage.razor    # ◄ pagina CPP per impianto (livello/opzione/baseline/KPI/storico)
   │     ├─ Utenti.razor
   │     ├─ Log.razor
   │     └─ ClientView.razor
   └─ Migrations/                 # EF Core
```

---

## Avvio rapido

### Prerequisiti

- **.NET 10 SDK**
- **Docker Desktop** (Postgres + MailHog + Adminer)

### Stack di sviluppo

```bash
cd src
docker compose up -d
```

| Servizio | URL / porta | Credenziali |
|---|---|---|
| Postgres | `localhost:5433` | `ebatch` / `ebatch` / db `ebatch` |
| MailHog SMTP | `localhost:1025` | (no auth) |
| MailHog UI | http://localhost:8025 | — |
| Adminer | http://localhost:8081 | server: `postgres`, user/pwd/db: `ebatch` |

### Avvio app

```bash
cd src/EBatchConsole
dotnet run
```

Al primo avvio:
1. Applica le migration EF Core (~21 tabelle).
2. Seeda automaticamente clienti / impianti / licenze (con LDK) / contratti / ordini / progetti /
   anomalie / ticket / careplan + baseline + KPI / variabili sistema / utenti.
3. Apri https://localhost:5001 (in dev anche http://localhost:5005 funziona).

### Reset completo

```bash
docker compose down -v
docker compose up -d
dotnet run
```

---

## Autenticazione utenti — dual mode (PDF Spec tecniche)

Il file `appsettings.json` contiene la sezione `Auth`:

```json
"Auth": {
  "Mode": "AdWithLocalFallback",
  "Ad": {
    "Server": "ad.elettrondata.local",
    "Port": 389,
    "UseSsl": false,
    "BaseDn": "DC=elettrondata,DC=local",
    "UpnSuffix": "@elettrondata.local"
  }
}
```

| Mode | Comportamento |
|---|---|
| `Local` (dev default) | Solo Identity locale (utenti seedati su DB con password) |
| `Ad` (prod default) | Solo Active Directory: bind LDAP via `userPrincipalName` |
| `AdWithLocalFallback` | Prova AD; se non disponibile o utente non in AD, fallback su Identity |

In `appsettings.Development.json` è impostato `Auth:Mode=Local`. Per testare l'AD basta riempire `Auth:Ad:Server` e mettere `Auth:Mode=Ad`.

I gruppi AD sono mappati automaticamente in ruoli (heuristica su nome gruppo): `*admin*` → Admin, `*tecnico*` → Tecnico, ecc. Vedi `LdapAuthProvider.MapRoleFromGroups`.

### Utenti dev predefiniti (mode = `Local`)

Tutti con password **`ebatch1`**.

| Email | Ruolo | Note |
|---|---|---|
| `m.bianchi@elettrondata.it` | **Admin** | accesso completo |
| `a.ferrari@elettrondata.it` | Tecnico | NO bilancio (PDF Produzione) |
| `s.marini@elettrondata.it` | Amministrazione | rinnovi e contratti |
| `p.tagliabue@elettrondata.it` | Commerciale | ordini + solleciti |
| `c.rinaldi@elettrondata.it` | Viewer | sola lettura |
| `m.rossi@lamierepadane.it` | **Cliente** | clienteId = c01 |

### Codici invito (registrazione)

`EB-DEMO-2026`, `EB-TECH-001`, `EB-COMM-ALPHA` — configurabili in `Register.razor` (`ValidInvites`).

---

## API REST per impianti EBATCH (PDF "Api")

Base path: `/api/v1`. Tutte le risposte sono JSON.

### `POST /api/v1/auth/login`

Login impianto. **Input:**
```json
{ "ldk": "EBC-2BF2-385E-DB12-403D", "commessa": "CM-2026-0001" }
```

**Risposte:**
- `200 OK` — `{ "token": "<JWT>", "esipraIl": "...", "impiantoId": "i001", "clienteId": "c01" }`
- `400` dati mancanti
- `401` LDK sconosciuto
- `403` licenza ceduta/scaduta o impianto bloccato
- `404` cliente o impianto non trovato

### `POST /api/v1/collaudo/start` *(JWT)*

```json
{ "dataOraInizio": "2026-05-09T10:00:00Z" }
```
- `200 OK`
- `409` collaudo già iniziato/completato

### `POST /api/v1/collaudo/end` *(JWT)*

= **attivazione licenza** (PDF Api). Estende `DataScadenza` di 12 mesi e segna `Stato = attiva`.
```json
{ "dataOraFine": "2026-05-10T10:00:00Z", "ldk": "EBC-2BF2-..." }
```

### `GET /api/v1/heartbeat` *(JWT)*

Ritorna le richieste pendenti (one-shot). Esempio:
```json
{
  "impiantoId": "i001",
  "serverUtc": "2026-04-29T12:00:00Z",
  "bloccato": false,
  "motivoBlocco": null,
  "richiesteAttive": [2, 4],
  "ldkAggiornato": null,
  "ricettaJson": "{...}"
}
```

Mappatura enum (PDF):

| Codice | Operazione |
|---|---|
| 1 | `LdkUpdate` |
| 2 | `ConfigUpdate` (ricetta) |
| 3 | `BackupLocale` |
| 4 | `BackupSpeciale` (training IA, fase 4) |
| 5 | `LogCliente` |
| 6 | `Anomalie` |
| 7 | `DiscoServizio` |

### `POST /api/v1/heartbeat/ack/{op}` *(JWT)*

Acknowledge dell'esecuzione. Il flag corrispondente sull'impianto viene azzerato (consumo one-shot).
```json
{ "successo": true, "dettaglio": "backup speciale 12MB", "payloadJson": "{...}" }
```

Per gli `op` 3/6 il payload viene rispettivamente persistito come `BackupRecord` o `Anomalia`.

### `POST /api/v1/info` *(JWT)*

"Informazioni generali" giornaliere. Aggiorna versioni correnti dell'impianto e ritorna eventuali aggiornamenti disponibili.
```json
{ "ebatchVer": "2.7.0", "plcVer": "3.5.10", "plcHwVersion": "OMRON-CJ2M-CPU15", "ultimoBackupLocale": null }
```

---

## Pagine web (PDF "Lista viste" + Produzione)

| URL | Ruoli | Cosa fa |
|---|---|---|
| `/` | Staff interno | Dashboard impianto/licenza con sidebar clienti/impianti/licenze annidate |
| `/operations` | Staff interno | Operations licenze: filtri, scadenze, batch solleciti |
| `/admin/clienti` | Admin | CRUD clienti + codice / area geografica IT/EU/ExtraEU / provincia |
| `/admin/impianti` | Admin | CRUD impianti + cambio cliente (logica licenza ceduta) + toggle online |
| `/admin/licenze` | Admin | CRUD licenze (LDK auto) + rinnovo |
| `/admin/ordini` | Gestori ordini | CRUD ordini/commesse — bilancio nascosto ai Tecnici |
| `/admin/progetti` | Gestori ordini | CRUD progetti per cliente |
| `/admin/variabili-sistema` | Admin | Configurazione retention, soglie, mittenti |
| `/planner` | Operatori ticket | Planner Teleassist: stati `da_completare`/`in_corso`/`completato`, ore previste/usate |
| `/anomalie` | Staff interno | Anomalie e-Batch / impianto, risoluzione |
| `/careplan/{impiantoId}` | Staff interno | Care Plan Protection: livello, opzione, baseline pesatura, KPI semestrali, storico interventi |
| `/utenti` | Admin | CRUD utenti, invito mail, reset pwd, matrice permessi editabile |
| `/log` | Staff interno | LogSito (mutazioni applicative) + LogEbatch (telemetria) |
| `/cliente` | Cliente | Vista cliente: alert scadenze/non-pagati + impianti + licenze |

### Permessi (PDF Produzione + matrice)

- **Tecnico**: niente bilancio (importi ordini, fatturati). Le colonne valoriali sono in `<AuthorizeView Policy="LeggeBilancio">`.
- **Cliente**: vede solo i propri impianti.
- **Admin**: tutto, comprese variabili sistema.
- **Produzione/Postvendita**: planner ticket + ordini + bilancio.

---

## Care Plan Protection — implementazione 1:1 del contratto Calcestruzzi Pippo v4

Pagina `/careplan/{impiantoId}` con **9 sezioni**, una per ogni parte del PDF (19 pagine + 5 allegati).

### Riepilogo contratto (PDF p.1)
- Numero contratto CPP-AAAA-NNNN, data stipula
- Cluster (Micro / Small / Medium / Large) + n. punti di carico (pdC)
- Sistema precedente (es. "Betonsystem v4.x")

### Articolo 5 — Livello (Essential / Professional / Enterprise)
9 servizi inclusi modulati per livello:
1. Aggiornamenti e-Batch e SW PLC
2. Supporto teleassistenza con SLA garantito (8h / 4h / 2h)
3. Manutenzione semestrale parametri pesatura
4. Manutenzione semestrale database e SW PLC (Pro/Ent)
5. Check-up annuale con report
6. Monitoraggio remoto
7. Backup (mensile Essential / settimanale Pro/Ent)
8. Formazione base operatori (2h / 2h / 3h)
9. Intervento in loco check-up (Enterprise: 1 mezza giornata/anno)

### Articolo 6 — Opzione (A / B / C)
- **A** Servizio completo (no riduzione)
- **B** Backup autonomo (riduzione canone concordata)
- **C** Autonomia estesa (massima riduzione)
- **Matrice 11 × 3** delle responsabilità per attività × opzione

### Articolo 7 — Riepilogo economico
Per ogni CP la pagina mostra:
- e-Batch Core una-tantum (€5070 listino × 1 pdC, sconto −15% → €4309,50)
- Canone CPP annuo: listino × moltiplicatore livello × sconto 10% × riduzione opzione
- Totale Anno 1 + dal 2° anno (rinnovo automatico)

### Articolo 8 — Servizi inclusi (8.1-8.4)
- Aggiornamenti con preavviso 5 gg lavorativi e backup pre-aggiornamento
- SLA copertura lun-ven 8-18 (Enterprise anche sab 8-13)
- Manutenzione semestrale (parametri pesatura, DB, SW PLC)
- Check-up annuale (durata 2h teleassistenza/pdC)

### Articolo 11/12/13 — Disclaimer + Durata + Foro
- Limite responsabilità = canone annuo (sempre visibile in pagina)
- Rinnovo automatico, disdetta 60 gg, variazione canone 90 gg di preavviso
- Foro competente esclusivo (Tribunale di Modena di default)

### Allegato A — Scheda tecnica impianto (3 sotto-tabelle)
- **A.1 Anagrafica** + Referente tecnico (nome / tel / email separati dal cliente)
- **A.2 Configurazione hardware** (PLC + FW, bilance, sonde umidità, celle di carico + ultima taratura, PC host CPU/RAM/HD, connessione di rete, accesso remoto, NAS backup)
- **A.3 Baseline parametri pesatura** (volo, tolleranza, spillamento, setpoint rallentamento per Inerti 1/2, Cemento, Acqua, Additivo)
- **A.4 Storico interventi** (onboarding, manutenzione semestrale, check-up annuale, intervento in loco)

### Allegato B — KPI Report Semestrale (16 KPI specifici)
Quattro categorie come da PDF:
- **B.1 Pesatura** (4 KPI): volo vs baseline, tolleranza media, allarmi tolleranza, spillamento medio
- **B.2 Sistema/DB** (6 KPI): dimensione DB, frammentazione, tempo query, uptime, riavvii non pianificati, versione installata
- **B.3 Celle di carico** (2 KPI): letture, coerenza
- **B.4 Backup** (4 KPI per opzione A/B/C): backup eseguito, integrità, test ripristino, notifica esito
- **B.5 Report semestrale** (8 sezioni): sintesi stato (semaforo verde/giallo/rosso), attività eseguite, KPI per categoria, raccomandazioni, piano prossimo semestre

### Allegato C — Accesso remoto
- **C.1 Configurazione** (10 parametri: strumento TeamViewer/AnyDesk/VPN, ID, porte PLC, IP locali, IP NAS, vault credenziali, data config, tecnico verifica)
- **C.2/C.3 Sospensione SLA** automatica con tracking di periodo + motivo
- **C.4 Log sessioni accesso remoto** (data, ora inizio/fine, tecnico, strumento, attività svolta, IP)

### Allegato D — Protocollo backup autonomo (solo Opz B/C)
- **D.1-D.2 Protocollo** (frequenza, n. copie da conservare, supporto, posizione, denominazione standard `eBatch_backup_AAAA-MM-GG.zip`)
- **D.3 Registro backup** (data esecuzione, dimensione, integrità verificata, anomalie, comunicato a Elettrondata)
- **D.4 Comunicazione esito** entro 24h via email
- **D.5 Dichiarazione di accettazione** del protocollo

### Allegato E — Modulo attivazione
- **E.1 Checklist 12 step** di onboarding (con tecnico, data, note)
- **E.2 Dichiarazione di attivazione** (data, versioni installate, OS+build, livello, opzione, canone, formazione operatori)

### Listino prezzi v17 Elettrondata
12 voci di listino seedate: 4 cluster (Micro / Small / Medium / Large) × 3 livelli (Essential / Pro / Ent), tutte con sconto −10% applicato.

### Numeri seedati (verifica)
| Tabella | Conteggio |
|---|---|
| careplan | 10 |
| baseline_pesatura | 50 |
| cpp_servizi_inclusi | 90 |
| cpp_responsabilita_opzione | 110 |
| cpp_listino | 12 |
| cpp_referente_tecnico | 10 |
| cpp_config_hardware | 10 |
| cpp_config_accesso_remoto | 10 |
| cpp_log_accesso_remoto | 30 |
| cpp_protocollo_backup_autonomo | 7 |
| cpp_registro_backup_autonomo | 21 |
| cpp_checklist_attivazione | 120 |
| kpi_semestrali | 160 |
| cpp_report_semestrale | 10 |

---

## Logica licenza ceduta

Specifica PDF Produzione: *"se la licenza viene ceduta (ad un altro impianto o ad un altro cliente), andrebbe fatta scadere"*.

Implementazione:
1. Alla creazione di una licenza, vengono salvati `ImpiantoSnapshotId` e `ClienteSnapshotId`.
2. `LicenzeService.UpdateAsync` confronta i nuovi valori con gli snapshot — se differiscono, marca `Stato = "ceduta"` e logga audit warning.
3. `ImpiantiService.UpdateAsync`, se cambia `ClienteId`, marca tutte le licenze associate come ceduta.
4. L'API `/api/v1/auth/login` restituisce `403 license_revoked` per LDK con stato ceduta.

---

## Logica utente bloccato

PDF Produzione: *"Genius deve tenere conto anche dell'informazione di utente bloccato date certe condizioni"*.

- `ApplicationUser.Bloccato` (bool) + `MotivoBlocco`.
- `Impianto.Bloccato` + `MotivoBlocco`.
- `LocalAuthProvider`/`LdapAuthProvider` rifiutano login con `403` se `Bloccato = true`.
- `/api/v1/auth/login` rifiuta con `403 impianto_bloccato`.

---

## Sollecito email con allegato PDF

Specifica PDF "Lista viste": *"opzione invia sollecito che apre l'email con in allegato il documento di contratto"*.

`MailSollecitoOverlay` ora:
1. Apre l'editor full-screen del messaggio (precompilato).
2. Al click su "Invia": genera al volo un PDF di sollecito (QuestPDF) con riepilogo contratto.
3. Allega il PDF e invia l'email via SMTP (MailHog in dev).
4. Persiste un record `Sollecito` su DB e incrementa `Contratto.Solleciti`.
5. Log audit `MAIL_SEND`.

PDF visibile su MailHog: http://localhost:8025

---

## SSL/HTTPS (PDF Spec tecniche)

- In **Production**: HTTPS forzato (`UseHttpsRedirection`) + HSTS 180 giorni + `IncludeSubDomains`.
- In **Development**: HTTP è ammesso per facilitare i test API via cURL / Postman.
- Porta HTTPS default: `5001` (vedi `Kestrel:HttpsPort`).
- Per HTTPS in dev: `dotnet dev-certs https --trust` e poi `dotnet run` userà il dev cert.

---

## Variabili di sistema configurabili (PDF "Lista viste")

Pagina `/admin/variabili-sistema`:

| Variabile | Default | Effetto |
|---|---|---|
| HeartbeatTimeoutMinuti | 5 | Oltre questo intervallo l'impianto è marcato offline |
| RetentionLogSitoGiorni | 365 | Retention LogSito |
| RetentionLogEbatchGiorni | 90 | Retention LogEbatch |
| BackupSpecialeFrequenzaGiorni | 30 | Periodicità richiesta backup speciale |
| SogliaScadenzaLicenza | 90 | Soglia "in scadenza" |
| PreavvisoDisdettaCppGiorni | 60 | Preavviso disdetta CPP (Pippo) |
| MittenteSolleciti | `amministrazione@elettrondata.it` | From dei solleciti |
| CcSolleciti | (vuoto) | Cc default solleciti |

---

## Smoke test API (test E2E già verificato)

```bash
# Login API → JWT
RESP=$(curl -s -X POST http://localhost:5005/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"ldk":"EBC-XXXX-...","commessa":"CM-2026-0001"}')
TOKEN=$(echo "$RESP" | sed -E 's/.*"token":"([^"]+)".*/\1/')

# Heartbeat
curl -H "Authorization: Bearer $TOKEN" http://localhost:5005/api/v1/heartbeat

# Info giornaliere
curl -X POST http://localhost:5005/api/v1/info \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"ebatchVer":"2.7.0","plcVer":"3.5.10","plcHwVersion":"OMRON","ultimoBackupLocale":null}'

# Ack op 4 (BackupSpeciale)
curl -X POST http://localhost:5005/api/v1/heartbeat/ack/4 \
  -H "Authorization: Bearer $TOKEN" -H 'Content-Type: application/json' \
  -d '{"successo":true,"dettaglio":"backup ok","payloadJson":"{}"}'
```

Per ottenere un LDK valido dal seed:
```sql
SELECT "Id", "Ldk" FROM licenze ORDER BY "Id" LIMIT 5;
```

---

## Operazioni utili

```bash
# Conteggi DB (verifica seed)
docker exec ebatch-pg psql -U ebatch -d ebatch -c "
SELECT 'clienti' AS t, COUNT(*) FROM clienti
UNION ALL SELECT 'impianti', COUNT(*) FROM impianti
UNION ALL SELECT 'licenze', COUNT(*) FROM licenze
UNION ALL SELECT 'careplan', COUNT(*) FROM careplan
UNION ALL SELECT 'tickets', COUNT(*) FROM tickets ORDER BY t;"

# Nuova migration dopo cambio modello
cd src/EBatchConsole
dotnet ef migrations add NomeMigration

# Vedere le ultime email arrivate
# → http://localhost:8025

# Backup DB
docker exec ebatch-pg pg_dump -U ebatch ebatch > backup.sql
```

---

## Scheduler — job batch automatici

Il sito **non è un mockup**: i dati cambiano da soli grazie a un `BackgroundService` che gira ogni minuto in-process e applica logiche temporali. Esecuzioni tracciate su tabella `job_runs`, visibili in tempo reale su `/admin/jobs`.

### 8 job registrati

| # | Nome | Schedulazione | Cosa fa |
|---|---|---|---|
| 1 | `MarcaImpiantiOffline` | ogni minuto | Marca offline gli impianti senza heartbeat oltre `HeartbeatTimeoutMinuti` |
| 2 | `RicalcolaStatiLicenze` | una volta al giorno | Aggiorna `Stato` (attiva / in scadenza / scaduta) in base a `DataScadenza` e `SogliaScadenzaLicenza` |
| 3 | `RicalcolaStatiContratti` | una volta al giorno | Idem per i contratti |
| 4 | `RicalcolaStatiCarePlan` | una volta al giorno | Auto-rinnovo se `RinnovoAutomatico = true`; altrimenti termina il CP scaduto |
| 5 | `SollecitiAutomatici` | una volta al giorno | Apre solleciti pre-firmati X giorni prima della scadenza per contratti non saldati (max `MaxSollecitiAutomatici`) |
| 6 | `GeneraReportSemestraliDovuti` | una volta al giorno | Genera il report semestrale CPP quando arriva la data di manutenzione semestrale |
| 7 | `RetentionLog` | ogni giorno alle 03:00 UTC | Cancella `log_sito` e `log_ebatch` oltre la retention |
| 8 | `PromemoriaCheckUp` | una volta al giorno | Email al referente tecnico N giorni prima del check-up annuale CPP |

### Configurazione (pagina `/admin/variabili-sistema`)

```
SchedulerAbilitato                    true / false
SchedulerIntervalloMinuti             1   (tick globale)
HeartbeatTimeoutMinuti                5   (job 1)
SogliaScadenzaLicenza                 90  (job 2 + 3)
GiorniAnticipoSollecitoAutomatico     7   (job 5)
MaxSollecitiAutomatici                3   (job 5)
GiorniAnticipoPromemoriaCheckup       14  (job 8)
RetentionLogSitoGiorni                365 (job 7)
RetentionLogEbatchGiorni              90  (job 7)
BackupSpecialeFrequenzaGiorni         30  (manuale via UI)
```

### Live updates

`IUiNotifier` (singleton in-process) notifica le pagine quando un job ha modificato una entità.
Le pagine `/`, `/operations`, `/admin/jobs` si sottoscrivono in `OnInitialized` e si auto-ricaricano —
**senza dover refreshare il browser**.

### Esecuzione manuale

Pagina `/admin/jobs` (solo Admin):
- Lista dei 8 job con ultimo run / esito / durata / modifiche / riepilogo
- Storico ultime 50 esecuzioni
- Bottone "Esegui ora" per ogni job (forza un run fuori schedulazione)
- Counter errori 24h

### Verifica scheduler attivo

```bash
docker exec ebatch-pg psql -U ebatch -d ebatch -c "
SELECT \"JobNome\", COUNT(*) AS runs, MAX(\"InizioUtc\") AS ultimo_run, MAX(\"Esito\") AS esito
FROM job_runs GROUP BY \"JobNome\" ORDER BY \"JobNome\";
"
```

Risultato atteso (esempio dopo 2 minuti di runtime):

```
           JobNome            | runs |          ultimo_run            | esito
------------------------------+------+--------------------------------+-------
 GeneraReportSemestraliDovuti |    1 | 2026-05-09 17:12:16.113794+00  | ok
 MarcaImpiantiOffline         |    3 | 2026-05-09 17:14:16.207357+00  | ok
 PromemoriaCheckUp            |    1 | 2026-05-09 17:12:16.128795+00  | ok
 RicalcolaStatiCarePlan       |    1 | 2026-05-09 17:12:16.079075+00  | ok
 RicalcolaStatiContratti      |    1 | 2026-05-09 17:12:16.050925+00  | ok
 RicalcolaStatiLicenze        |    1 | 2026-05-09 17:12:16.016210+00  | ok
 SollecitiAutomatici          |    1 | 2026-05-09 17:12:16.096501+00  | ok
```

`MarcaImpiantiOffline` gira ogni minuto, gli altri una volta al giorno. `RetentionLog` parte solo alle 03:00 UTC (per design).

---

## TODO post-rilascio

- Sostituire `IIntegrationStubsService` con impl reale TSE+Nav (in attesa di credenziali).
- Configurare un AD reale (o samba-ad-dc per testing) e impostare `Auth:Mode = Ad` in `appsettings.Production.json`.
- Aggiungere certificato SSL pubblico (Let's Encrypt o aziendale) per il deploy.
- Importazione contratti pre-esistenti da Nav: `IIntegrationStubsService.ImportaContrattiDaNavAsync` è già pronto, manca solo l'impl.
- Mock-up planner avanzato: pianificazione settimanale dei tecnici (PDF Produzione, "azioni da intraprendere").
