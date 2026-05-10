# GENIUS - Specifiche Tecniche / API / Integrazioni

**Angolo di lettura:** TECNICO / API / Integrazioni
**Fonte:** `docs/Riunione-2026-05-07.txt` (riunione interna Elettrondata, 2026-05-07)
**Scopo:** estrarre vincoli tecnici verificabili per il back-end di GENIUS, ignorando UI/stile.

---

## 1. API REST

### 1.1 Heartbeat / monitoraggio EBATCH
- **Descrizione:** ogni installazione iBatch (alias EBATCH) invia periodicamente uno heartbeat al server GENIUS via API. Payload include almeno: versione software, stato PLC, stato iBatch.
- **Edge case:** la dashboard deve mostrare lo stato online/offline dell'iBatch in tempo (quasi) reale; manca specifica su frequenza di polling e timeout di "offline".
- **Citazione [0:05:39 -> 0:06:01]:** *"ogni batch venduto manda al server tramite ovviamente comunicazione con API delle informazioni di dire versione, stato, PLC, stato, i batch comunque un heartbeat una pulsazione ogni tanto e noi vediamo che nella dashboard è online quell'iBatch con quella versione e così via"*

### 1.2 Pull aggiornamenti LDK / configurazione
- **Descrizione:** l'iBatch fa polling al server chiedendo se ci sono aggiornamenti da scaricare (LDK o altro).
- **Edge case:** l'aggiornamento LDK è il meccanismo con cui passa la nuova data di scadenza del contratto di assistenza dopo un rinnovo; se il cliente non rinnova non viene inviato alcun aggiornamento e l'iBatch continua a operare (warning, non bloccante).
- **Citazione [0:06:18 -> 0:06:26]:** *"noi mandiamo l'aggiornamento automatico per l'LDK tramite i server iBatch chiede al server hai un aggiornamento da darmi per l'LDK o altro"*
- **Citazione [0:07:00 -> 0:07:14]:** *"non è bloccante però è un warning che ti esce... il cliente continua a lavorare"*

### 1.3 API verso il sistema di rilevazione ore (sostituto di Navision)
- **Descrizione:** il sistema che sostituirà NAV per la rilevazione ore esporrà API a cui GENIUS invierà le ore di assistenza.
- **Citazione [0:49:01 -> 0:49:05]:** *"mettici anche un'API a cui si può collegare a Genius... C'è già. L'ho già previsto."*
- **Edge case:** GENIUS NON gestisce internamente il cartellino, solo invia. Direzione del flusso: GENIUS → sistema esterno ore.

---

## 2. Integrazioni esterne

### 2.1 TSE (gestionale - sostituirà NAV)
- **Anagrafica clienti:** GENIUS legge anagrafica clienti da TSE.
- **Citazione [0:06:08]:** *"prendiamo l'anagrafica dei clienti dal TSE"*
- **Stato cliente / blocco:** GENIUS deve ricevere lo stato "cliente bloccato" dal gestionale (preferibilmente TSE, fallback NAV finché vivo).
- **Citazione [0:35:05 -> 0:35:14]:** *"un'informazione che deve ricevere Genius da qualche altro... Da gestionare. Da te a sé. Perché c'è anche in te a sé."*

### 2.2 NAV (Navision - in dismissione, retro-compat necessaria)
- **Stato:** NAV verrà abbandonato; tabelle gestione contratti di assistenza vanno migrate su GENIUS.
- **Importazione iniziale:** importare dati e tabelle (causali, tipologie, contratti esistenti). NON copiare 1:1 tutti i campi: analisi colonna-per-colonna prima.
- **Citazione [1:03:00 circa]:** *"apre la maschera, campo per campo, capire che cos'è, cosa ci serve"*
- **Output retro-compatibilità:** unica retrocompatibilità richiesta è sull'output verso sistemi attuali (le ore lavorate confluiscono comunque in TeamSystem).
- **Citazione [0:51:13]:** *"La base data delle ore lavorate adesso è in Team System."*

### 2.3 TeleAssist (legacy ticketing, da sostituire)
- **Tecnologia attuale:** programma in Visual Basic (?) di ~15 anni, in uso dal 2023.
- **Citazione [0:59:54 -> 1:00:08]:** *"In Visualverti più o meno... È nostro... Lo stiamo usando da qualche anno. Dal 2023."*
- **Da inglobare in GENIUS:** funzioni ticket, tracciamento ore intervento, matching con Excel.

### 2.4 Sistema di rilevazione ore (StartWeb / cartellino dipendenti)
- **Direzione dati:** GENIUS invia ore di assistenza al sistema cartellino; non viceversa.
- **Citazione [0:50:14 -> 0:50:26]:** *"Il posto per fare la rilevazione delle ore è il cartellino del dipendente, quindi è lo start web."*
- **Edge case:** un tecnico inserisce ore in GENIUS sul ticket → propagazione automatica al cartellino, evitando doppio inserimento manuale.

### 2.5 Confluence (documentazione)
- Uso esplicito di Confluence per documentare decisioni di progetto. Non integrazione runtime.

---

## 3. Modelli dati (entità citate)

| Entità | Note |
|---|---|
| **LDK (licenza)** | Identificatore univoco per impianto; "l'unica cosa che non cambia mai" [0:15:46 -> 0:15:58]. Contiene la data di scadenza del contratto. |
| **Cliente** | Anagrafica importata da TSE. Ha stato (es. "bloccato") gestito dall'amministrazione. |
| **Impianto** | Legato a 0..1 LDK; può cambiare cliente (cessione); cantiere associato può cambiare se l'impianto viene spostato. |
| **Commessa** | Numerica; *commessa origine impianto* (chiusa) ≠ *commessa contratto* (attiva, per imputare ore). |
| **Contratto di assistenza** | Numero che cambia ad ogni rinnovo; non esiste oggi un "contratto origine". Tipologie: assistenza, manutenzione, licenze aggiornamento, canoni cartografici, contratto a ore. |
| **Modello/Tipologia contratto** | Es. CarPlan Base / Essenziale / Enterprise; canoni cartografici; DPS; assistenza costruttore (aperto). |
| **Causale** | Padre di Tipologia: Automazioni, Upgrade, Hardware, Software, Ricambi, Servizi. *"Servizi"* è padre delle tipologie di contratto. [0:28:02 -> 0:29:03] |
| **Ticket** | ID univoco; campi: cliente, impianto, problema, motivo, stato; aggiornamento automatico in base al processo; assegnato dal Service Manager al tecnico. |
| **Rapportino di collaudo** | Da digitalizzare; collegato a impianto + contratto attivo. |
| **Ore intervento** | Per ticket / commessa / dipendente / service esterno. Esempio "contratto a ore": 5 acquistate, 3 erogate, 2 residue. |
| **KPI/alert solleciti** | Livelli colore: giallo bianco → giallo arancio → giallo azzurro → rosso → nero (escalation fino ad amministratore delegato). |

---

## 4. Sicurezza / Auth / Ruoli

- **Ruoli citati:** Amministrazione (blocca cliente, gestisce solleciti), Commerciale, Produzione, Service Manager, Tecnico (assistenza), Service esterno, Admin/AD.
- **Policy di blocco cliente:** logica già esistente in NAV/TSE: bonifico → 2-4 settimane di attesa, poi blocco e sollecito; ricevuta bancaria → blocco immediato a insoluto. *"solo l'amministrazione blocca."* [0:36:46 -> 0:37:00]
- **Tracciamento temporale** obbligatorio sui ticket: *"deve esserci un tracciamento temporale di tutte le attività"* [0:43:41].
- **Vincoli espliciti non emersi:** nessuna menzione esplicita di SSL/TLS, JWT, OAuth, Active Directory, SMTP, rate limiting, gestione sessioni. Sono **derivabili** ma non specificati.

---

## 5. Workflow tecnici

### 5.1 Vendita → attivazione licenza
1. Commerciale crea ordine di vendita.
2. Ordine trasformato in commessa (stesso numero/codice, archivi separati).
3. Iter contabile su TSE (incasso → evasione → fatturazione).
4. Inserimento contratto (oggi manuale via F3 in NAV, futuro: GENIUS).
5. Generazione/associazione LDK all'impianto.

### 5.2 Rinnovo contratto
1. Nuovo numero di contratto + nuova commessa di riferimento.
2. Aggiornamento data scadenza in LDK → push verso iBatch via API pull.
3. Caso "100+ impianti / Heidelberg / Holcim": un'unica commessa cliente con N contratti DCA, ognuno legato al proprio impianto/LDK. *"potrebbe essere che io ho più contratti con una sola commessa, che è l'ordine del cliente"* [0:22:31].

### 5.3 Cessione impianto / cambio cliente
- LDK rimane invariato; cambia cliente associato → discriminante "scalare" (LDK → impianto → cliente).
- *"se la discriminante è sempre la licenza, quando arriva il dato, arriva la licenza che è legata a un impianto di un altro cliente... Quindi devi scalare la discriminante"* [0:20:14 -> 0:20:24].

### 5.4 Ticket / assistenza
1. Front line riceve telefonata → apre ticket (cliente, impianto, problema, motivo).
2. Verifica automatica contratto attivo per quel cliente/impianto.
3. Service Manager assegna ticket al tecnico.
4. Tecnico chiude/aggiorna ticket; ore inserite ricadono sul cartellino.
5. Output: aggiornamento dati commessa + cartellino + (eventuale) intervento.

### 5.5 Collaudo
- Rapportino digitale compilato sul campo (anche per service esterni); aggiorna stato impianto in GENIUS; collegamento a contratto di manutenzione CPP.

---

## 6. Background jobs / scheduler (impliciti)

- **Job heartbeat collector:** ricezione e archiviazione battiti iBatch.
- **Job notifica scadenze contratto:** alert al cliente e ad amministrazione (Noemi).
- **Job solleciti:** dashboard Marcella con escalation per livelli/colori.
- **Job push update LDK:** invio ad iBatch quando rinnovo registrato.
- Nessuna cadenza specifica indicata in trascrizione.

---

## 7. Storage / DB

- **Database GENIUS = unica fonte di verità** per contratti, ticket, dashboard solleciti.
- **Citazione [0:07:46]:** *"la base dati di Genius"* (esiste come entità separata da TSE/NAV).
- **Citazione [0:14:27 -> 0:14:31]:** *"Database di Genius, questo solo. Mettere sul database di Genius."*
- Anagrafica clienti **letta** da TSE (probabile read-through o sync, non specificato).
- Tipologie/causali contratti: tabelle da migrare da NAV a GENIUS.

---

## 8. Performance / Scalabilità

- **Scala citata:**
  - Heidelberg/clienti multi-impianto: 100+, 116, 150 impianti per cliente. *"un'unica con 116 impianti"* [0:23:00].
  - 25 impianti che possono spostarsi tra commesse [0:23:05].
- **Requisito derivato:** ricerca/filtro su tabelle contratti che resti usabile con migliaia di righe (oggi NAV "non riesci neanche a trovarlo" [0:09:15]).
- **Rinnovo cumulativo:** una commessa rinnova N contratti (bulk operation, automatica dopo prima associazione manuale).
- **Citazione [0:23:35 -> 0:23:39]:** *"la prima volta gli dovrai dire questi sono i 100 impianti... e dopo... Quello sarà automatico"*.

---

## 9. Decisioni aperte / da chiarire con team back-end

1. **Frequenza heartbeat iBatch** e soglia per stato "offline" (non specificata).
2. **Schema payload heartbeat** (versione, statoPLC, statoBatch): formato JSON? campi opzionali?
3. **Protocollo autenticazione** API iBatch ↔ server (token per impianto? mTLS? LDK come credenziale?).
4. **Sync TSE → GENIUS:** push da TSE, pull periodico, view diretta su DB?
5. **Sostituto di NAV per ore:** identità dello strumento ("c'è già... non si può dire" [0:48:48]) - serve schema API.
6. **Modello contratto-origine:** introdurre o no un id stabile cross-rinnovi? (decisione richiesta esplicitamente: *"Esiste il contratto origine o no? No"* [0:16:20]).
7. **Mapping causale → tipologia → modello CarPlan:** struttura tabellare definitiva.
8. **Gestione note/campi liberi:** esplicitamente da evitare *"il campo note in un software normale non dovrebbe esistere"* [0:32:36] → richiede campi strutturati equivalenti.
9. **Rilevazione ore tecnico:** "inizio attività / fine attività" in stile cronometro vs inserimento manuale verificato.

---

## 10. Vincoli espliciti vs derivabili

### Espliciti (citati)
- API heartbeat iBatch → GENIUS.
- API pull aggiornamenti LDK iBatch ← GENIUS.
- API GENIUS → sistema rilevazione ore (sostituto NAV).
- DB di GENIUS è la base dati primaria; anagrafiche da TSE.
- Stato cliente bloccato origina dal gestionale (TSE).
- Tracciamento temporale ticket obbligatorio.
- Tipologie contratto: assistenza, manutenzione, licenze aggiornamento, canoni cartografici, contratti a ore.
- Scala: 100+ impianti per cliente.
- Discriminante stabile = LDK.

### Derivabili (non specificati ma implicati)
- Autenticazione API (token/cert per iBatch).
- HTTPS/TLS per tutte le comunicazioni esterne.
- Audit log lato server per tracciamento temporale.
- Indicizzazione DB su LDK, cliente_id, impianto_id, contratto_numero.
- Job scheduler per heartbeat collector, alert scadenze, solleciti.
- Gestione concorrenza per rinnovi cumulativi (lock/transazione su batch di N contratti).
- Webhook o polling su TSE per cambio stato cliente.
- Integrazione SMTP per notifiche scadenza (citate verso cliente + Noemi/Marcella) ma protocollo non specificato.

---

*Fine documento - circa 1450 parole.*
