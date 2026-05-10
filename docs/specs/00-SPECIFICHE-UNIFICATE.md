# GENIUS — Specifiche unificate riunione 2026-05-07

> **Documento sintesi** prodotto consolidando 5 letture indipendenti della trascrizione
> `docs/Riunione-2026-05-07.txt` (1612 righe, 1h04m).
> Fonti: `01-funzionale.md`, `02-tecnico.md`, `03-contratti.md`, `04-permessi.md`, `05-note-tab.md`.
>
> Partecipanti: **Leonardo** (sponsor/visione), **Enrico** (gestionale/processi), **Lorenzo**
> (sviluppo, in remoto), **Vania**, **Noemi** (amministrazione/rinnovi), **Marcella**
> (solleciti), tecnici assistenza.
>
> Nome provvisorio: **Genius** (Leonardo, 0:05:09).

---

## 1. Perimetro & visione

- **Scopo**: applicativo affianco al gestionale per la gestione di **assistenze e contratti
  attivi**, NON un gestionale completo (0:51:39).
- Sostituisce l'attuale gestione contratti di assistenza (oggi su NAV); migra a database
  Genius (0:14:23, 0:14:31): «*Database di Genius, questo solo. Mettere sul database di
  Genius.*»
- Si interfaccia via API a:
  - **TSE** (anagrafica clienti, stato cliente),
  - **sostituto futuro di NAV** (rilevazione ore, identità non comunicabile in riunione,
    "c'è già" — 0:48:48),
  - **iBatch / EBATCH** installati (heartbeat e pull aggiornamenti),
  - **TeamSystem** (output ore lavorate, retro-compat solo sull'output — 0:51:13).

---

## 2. Modello dati canonico (entità chiave)

| Entità | Caratteristiche |
|---|---|
| **LDK / licenza** | **Discriminante stabile invariante** dell'intero sistema (0:15:46–0:15:58); contiene la data scadenza contratto (0:06:41); resta invariato a rinnovo e cessione. |
| **Cliente** | Anagrafica letta da TSE; campo "stato" (incluso `bloccato`) origina dal gestionale. |
| **Impianto** | Legato a 0..1 LDK (può non avere LDK se non è EBATCH); cantiere associato può cambiare; ha codice + dotazioni + storico evoluzioni (0:31:49). |
| **Commessa origine impianto** | Numero che identifica l'origine vendita dell'impianto, **chiusa** dopo l'attivazione. |
| **Commessa contratto** | Distinta dalla commessa origine; è l'unica su cui si imputano le ore (0:16:36–0:16:43). |
| **Contratto** | Numero che cambia ad ogni rinnovo. NON esiste oggi un "contratto origine"; **proposta** di introdurlo come id stabile cross-rinnovi (0:16:14–0:16:22). |
| **Causale** | Padre della Tipologia. Causali base: Automazioni, Upgrade, Hardware, Software, Ricambi, **Servizi**. La causale "Servizi" è padre delle tipologie di contratto (0:28:01–0:29:03). |
| **Tipologia / Modello contratto** | Vedi §3. |
| **Ticket** | ID univoco; auto-aggiornato lungo il flusso; campi: cliente, impianto, problema, motivo, stato, tracciamento temporale. |
| **Rapportino di collaudo** | Vedi §6. |
| **Ore intervento** | Per ticket / commessa / dipendente / service esterno; output verso sistema cartellino esterno. |

---

## 3. Tipologie contrattuali

Famiglie esplicitamente menzionate nella riunione:

1. **Contratto di assistenza** (oggi personalizzazione interna NAV, da migrare).
2. **Contratto di manutenzione**.
3. **Licenze di aggiornamento**.
4. **Canoni cartografici** (cartografia / DPS).
5. **Contratto a ore** (pacchetto prepagato; ore acquistate / consumate / residue come campi
   tipizzati — 0:32:43).
6. **Assistenza del costruttore** (aperto, senza scadenza definita — 0:29:25).
7. **Contratto base** (durata 1 anno — 0:29:18).
8. **Care Plan Protection** in tre livelli: **Base / Essential / Enterprise** (0:29:01,
   0:29:59).

> **Importante**: la riunione **non** menziona opzioni A/B/C, matrice 11×3 di responsabilità,
> 9 servizi inclusi del CPP, allegati A–E. Quegli elementi vengono dal contratto Calcestruzzi
> Pippo v4 (PDF separato) e **non risultano confermati o discussi** in questa riunione.

---

## 4. Workflow contrattuali

### 4.1 Vendita → attivazione licenza
1. Commerciale crea ordine di vendita.
2. Ordine si trasforma in commessa (stesso numero/codice, archivi separati).
3. Trasferimento automatico su TSE per iter contabile (anticipo → evasione → fattura).
4. Inserimento contratto (oggi manuale F3 in NAV; futuro: in Genius).
5. Generazione/associazione **LDK** all'impianto.

### 4.2 Rinnovo
- **Cambia** numero contratto + commessa di riferimento + scadenza.
- **NON cambia** LDK.
- L'LDK riceve push della nuova scadenza via API (l'iBatch fa pull).
- **Caso 100+/116/150 impianti**: una commessa cliente raggruppa N DCA, uno per impianto,
  ognuno collegato al proprio LDK (Heidelberg, Holcim, In.Cam — 0:22:31, 0:23:00).
- **Rinnovo cumulativo**: la prima volta associazione manuale, dopo automatica
  (0:23:35–0:23:39).

### 4.3 Cessione (cliente A → cliente B)
- LDK invariato; cambia cliente associato (e potenzialmente impianto).
- **Workflow**: interruzione contratto attuale + apertura nuovo contratto.
- **Semi-automatico**: il dato arriva, l'utente concede manualmente (0:18:43–0:18:50).

### 4.4 Solleciti & blocco cliente (Marcella, amministrazione)
- **Owner** solleciti = amministrazione (Marcella). Dashboard solleciti richiesta.
- **Trigger blocco**:
  - bonifico → attesa 2 (–4) settimane post scadenza → blocco + sollecito;
  - ricevuta bancaria → all'insoluto → blocco + sollecito;
- **Solo l'amministrazione** può bloccare (0:36:46): «*Non è né il commerciale, né la
  produzione.*»
- **Escalation alert** per stato sollecito: **giallo bianco/arancio/azzurro → rosso →
  nero** (0:37:23). Al "nero" è coinvolto l'**Amministratore Delegato**; per riattivare
  pagamento dovuto + "tangente" (penale interna).
- **Blocco cliente vs blocco assistenza**: NAV li distingueva — decisione finale Genius
  rimandata.
- **Effetti del blocco**: niente offerte avanti, niente nuove assistenze su impianti
  bloccati (anche se contratto assistenza pagato!), niente spedizioni materiale.
- **Stato cliente "bloccato"** deve arrivare a Genius dal gestionale (TSE preferito).
- **ESCLUSO**: campo "grado di affidabilità cliente" (0:38:31): «*Che cazzo, non serve a me.*»

---

## 5. Sistema ticket assistenza (sostituto Teleassist)

Tre livelli operativi (0:41:14):
1. **Front line** (risposta telefonica): apre ticket con cliente, impianto, problema,
   motivo. **Verifica obbligatoria** presenza contratto attivo (0:41:51): «*c'ha il
   contratto di assistenza? Sì allora ti rispondo.*»
2. **Service Manager** (figura gestionale, NON tecnico — 1:01:03): assegna il ticket al
   tecnico.
3. **Tecnico**: lavora il ticket, registra ore, corrobora le info finali.

- **ID ticket univoco** auto-aggiornato dal processo.
- **Tracciamento temporale obbligatorio** di tutte le attività (0:43:43).
- Sostituisce **TeleAssist** (legacy Visual Basic, in uso dal 2023, ~15 anni di età —
  0:59:54).

---

## 6. Rilevazione ore e collaudo

### Ore
- Tecnico inserisce ore sul ticket; Genius **NON è** il sistema cartellino aziendale
  (0:45:19).
- **Modalità preferita**: timer "inizio attività / fine attività" (0:53:46).
- Le ore confluiscono via **API** verso il sistema sostituto NAV (cartellino dipendenti, già
  previsto, identità non rivelabile — 0:48:43).
- Obiettivo: **analisi economica delle commesse**, non giustificazione orario lavorativo
  (0:55:55).
- Service esterni inseriscono ore allo stesso modo dei tecnici interni (1178).

### Collaudo digitale
- Digitalizzazione del **rapportino di collaudo** oggi cartaceo (0:33:30).
- Vale per **tutte le automazioni**, non solo CPP (0:33:42).
- Compilato in sede di collaudo da chi fa il collaudo (interno o service esterno).
- Output: stato collaudo OK + dati impianto + censimento (anche impianti "ideali" non
  gestiti, a fini informativi).

---

## 7. API REST richieste

| API | Direzione | Payload | Note |
|---|---|---|---|
| **Heartbeat iBatch** | iBatch → Genius | versione SW, stato PLC, stato iBatch | Frequenza/timeout offline non specificati. |
| **Pull aggiornamenti LDK** | iBatch → Genius | LDK chiede aggiornamento al server | LDK aggiornato dopo rinnovo, non bloccante. |
| **Output ore** | Genius → sistema esterno | ore/commessa/dipendente | Sostituto NAV "ha già un'API" (0:49:01). |

**Espliciti**: 3 API.
**Derivabili (non specificati)**: SSL/TLS, autenticazione (token? mTLS? LDK?), schema JSON,
SMTP per notifiche (cliente + Noemi/Marcella), rate limiting, sessioni.

---

## 8. Pagine, viste e dashboard

| Pagina/Dashboard | Cosa mostra | Ruolo |
|---|---|---|
| Dashboard impianti | Heartbeat, versione, stato online/offline | Tutti gli interni |
| Dashboard cliente "a cascata" | Cliente → impianti → assistenze (0:43:54) | Tutti gli interni |
| Dashboard solleciti | Lista contratti con stato sollecito a 5 livelli colore | Amministrazione (Marcella) |
| Vista contratto | N contratti per N impianti su una commessa, una **riga per impianto** ("ricerca scolastica" — 0:23:48) | Tutti gli interni |
| Vista impianto | Codice + dotazioni + storico evoluzioni + esito ultimo collaudo | Tutti gli interni |
| Vista ticket | Lista filtrabile + tracciamento temporale | Front line, Service Manager, Tecnico |
| Pagina commessa progetto Genius | Cartella di progetto: oggetto, finalità, obiettivi, tempistiche, risultati (0:58:12) | Interni |

**ESCLUSO**: campi note testo libero (0:32:30): «*Evitate i campi note, grazie.*» «*Il campo
note in un software normale non dovrebbe esistere.*» Tutto deve essere tipizzato in campi
strutturati.

---

## 9. Ruoli e permessi (per come emersi)

> ATTENZIONE: la riunione del 7 maggio 2026 **NON contiene** una specifica strutturata di
> ruoli applicativi. Si elencano figure aziendali e quanto si può ricavare dal contesto.

| Figura | Permessi positivi | Permessi negativi |
|---|---|---|
| **Amministrazione** (Noemi, Marcella) | Rinnovi contratti, gestione solleciti, **bloccare/sbloccare cliente** (fino al rosso) | — |
| **Commerciale** | Vendita ordini/contratti, vista scadenze canoni cartografici | **NON** può bloccare cliente (0:36:50) |
| **Assistenza / Tecnico** | Gestire ticket, registrare ore, completare info ticket, vedere stato impianto | Permessi su bilancio/fatturati: **non discussi** (gap) |
| **Service Manager** | Assegnare ticket ai tecnici (figura gestionale) | NON è tecnico (1:01:03) |
| **Front line** | Aprire ticket, verificare contratto attivo | — |
| **Amministratore Delegato** | Sbloccare clienti escalati al "nero" | — |
| **Service esterni** | Inserire ore di assistenza (al pari dei tecnici interni) | — |
| **Cliente** | Riceve warning scadenza | Visibilità altre info: **non specificata** (gap) |
| **Produzione / Postvendita** | Citati ma senza permessi definiti | (gap) |

**Gap importanti**: ruoli applicativi tipo Admin/Viewer, vista Cliente, AD+fallback locale,
audit log applicativo, GDPR, multi-tenancy → non trattati nella riunione.

---

## 10. Performance & scala

- **100+ / 116 / 150 impianti per cliente** (Heidelberg, In.Cam, Holcim — 0:23:00, 0:23:05).
- Ricerca/filtro deve restare usabile su tabelle con migliaia di righe (oggi NAV "non
  riesci neanche a trovarlo" — 0:09:15).
- **Rinnovo cumulativo**: bulk operation (manuale prima volta, automatica poi).

---

## 11. Pagine personali / editor / tab in-app

> **NON discusse in questa riunione.** Niente specifiche dirette su:
> - editor rich-text (Tiptap o altro);
> - slash menu (`/`), bottone `+` inline, mention/`@`;
> - blocchi heading/lista/tabella/codice/quote;
> - link interni a entità del dominio;
> - sistema di tab in-app con persistenza di stato;
> - autosave, versioning, formato storage;
> - privacy/condivisione note;
> - toolbar formattazione, dark mode, scorciatoie tastiera, full-width.
>
> Le decisioni implementative vanno raccolte da altre fonti (mock-up Visily, riunioni
> precedenti/successive, brief Lorenzo).

Riferimenti tangenziali nella riunione:
- "Evitate i campi note, grazie" — posizione netta contro testo libero non strutturato.
- "Una ricerca veloce" e "filtro" come esigenza generica per data lookup (0:15:38).
- Documentazione progetto **su Confluence** (esterna al prodotto, riga 1457).
- Mock-up con **Visily** (genera immagini non interattive, non Figma — 1518).

---

## 12. Esclusioni esplicite

Cosa **NON** deve essere fatto, da affermazioni esplicite della riunione:

1. **Genius non è un gestionale completo** (0:51:39).
2. **Niente campi note testo libero** (0:32:30).
3. **Niente "grado di affidabilità cliente" / CRM** (0:38:31).
4. **Niente import bulk dei dati NAV**: serve analisi maschera-per-maschera, campo-per-campo
   (0:53:04).
5. **Niente replica completa delle tabelle NAV**: solo retro-compat sull'output che oggi
   esce (0:52:46–0:52:55).
6. **Genius non gestisce il cartellino dipendenti** (0:45:19).

---

## 13. Decisioni rimandate / open issue

1. **Identità del sostituto NAV** per ore/cartellino (0:48:48).
2. **Mapping campo-per-campo NAV → Genius** ancora da fare (0:53:04).
3. **Termini contrattuali**: durata standard, rinnovo tacito, preavviso disdetta, foro,
   lingue, IVA, condizioni estero.
4. **Pricing & listini**, sconti, prezzi orari assistenza per livello CPP.
5. **Solleciti**: numero massimo, canali (PEC/email/raccomandata), allegati.
6. **Rapportino di collaudo digitale**: struttura del form non definita.
7. **Frequenza heartbeat** + soglia offline.
8. **Schema payload** API.
9. **Autenticazione API iBatch** (token? mTLS? LDK?).
10. **Sync TSE → Genius** (push? pull? view diretta?).
11. **"Contratto origine"**: introdurre o no.
12. **Modello multi-impianto** (riga per impianto vs annidamento cantieri).
13. **Blocco cliente vs blocco assistenza**: unificare o tenere distinti?
14. **Permessi**: matrice ruoli applicativi completa, vista cliente, AD/fallback locale,
    audit log.
15. **Care Plan**: matrice responsabilità A/B/C, 9 servizi inclusi, allegati A–E
    (presenti nel contratto Calcestruzzi Pippo v4 ma **non confermati** in questa riunione).
16. **Privacy/GDPR**, multi-tenancy.
17. **Workflow operativo Produzione** sul sito (Lorenzo lo chiede a fine riunione, rimandato
    — 1:03:33).
18. **Nome definitivo** del prodotto (Genius è provvisorio).

---

## 14. Citazioni notevoli (sintesi)

| Timestamp | Citazione | Implicazione |
|---|---|---|
| 0:05:09 | «Leonardo l'ha rinominato Genius.» | Nome provvisorio. |
| 0:14:23 | «Trasferirlo da NAPA a Genius.» | Migrazione contratti NAV → Genius. |
| 0:15:58 | «È la LLDK. È la licenza. Basta.» | LDK = unica discriminante stabile. |
| 0:18:46 | «Sarà semi-automatico.» | Cessione: dato arriva, conferma manuale. |
| 0:23:00 | «116 impianti.» | Scala. |
| 0:32:30 | «Evitate i campi note, grazie.» | Esclusione campi liberi. |
| 0:36:46 | «Non è né il commerciale, né la produzione.» | Solo amministrazione blocca. |
| 0:37:23 | «Rosso nero che quando si arriva al nero...» | Escalation 5 livelli. |
| 0:38:32 | «Che cazzo, non serve a me.» | Esclusione "affidabilità cliente". |
| 0:41:14 | «Risposta telefonica, gestione del ticket, assegnazione al lotto.» | Front line a 3 fasi. |
| 0:43:54 | «Dashboard principale dove per cliente vedi i suoi impianti...» | Cascata cliente → impianti → assistenze. |
| 0:45:19 | «Il posto per fare la rilevazione delle ore è il cartellino.» | Genius non gestisce cartellini. |
| 0:48:48 | «C'è già. Ma non si può dire.» | Sostituto NAV scelto, non rivelabile. |
| 0:51:39 | «È un applicativo di fianco.» | Non gestionale completo. |
| 0:53:04 | «Apri la maschera, campo per campo, capire che cos'è.» | No bulk import NAV. |
| 1:01:03 | «Non serve un tecnico per fare il manager service.» | Service Manager = figura gestionale. |
| 1:03:33 | «Non sono riuscito a chiedervi voi alla produzione cosa vi interessa.» | Produzione rimandata. |

---

*Fine documento. Vedi singoli .md per il dettaglio per angolo di lettura.*
