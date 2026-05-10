# 05 - Note / Editor / Tab / Navigazione

**Fonte**: `c:/Developer/GENIUS/docs/Riunione-2026-05-07.txt` (1612 righe, durata 1:04:43).

**Angolo di lettura**: pagine personali Notion-style, editor rich-text, slash menu, mention/link interni, sistema di tab in-app, toolbar, autosave, privacy.

---

## Avvertenza preliminare (importante)

La trascrizione del 7 maggio 2026 e' dedicata quasi interamente ad altri temi:

- gestione contratti di assistenza / licenze / LDK
- relazioni cliente-impianto-commessa
- ticketing dell'assistenza (Teleassist, front line / back line / management service)
- rilevazione ore e cartellini (interazione Genius vs strumento esterno tipo Start Web)
- abbandono di NAV e migrazione di logiche su Genius / TSE
- blocco cliente, alert di sollecito, stato del cliente

**Non sono presenti specifiche dirette su un "editor rich-text in stile Notion", su slash-menu (`/`), bottone `+` inline, mention/`@`, blocchi inseribili (heading/lista/tabella/codice/quote), tab in-app, autosave, versioning di pagine personali, toolbar di formattazione (Bold/Italic/Underline/Strike), allineamento, colori, font, scorciatoie da tastiera, dark mode, full-width, preview, esportazione o stampa di note.**

Cio' che la trascrizione contiene, attinente in modo solo tangenziale al tema "editor / note / tab / navigazione", e' raccolto qui sotto. Tutte le citazioni sono testuali.

---

## Editor rich-text

Nessuna specifica fornita nel meeting. La parola "editor" non compare mai nella trascrizione.

---

## Slash menu e blocchi

Nessuna specifica fornita. Non sono menzionati: slash menu, comando `/`, bottone `+` inline, blocchi heading / lista / tabella / codice / quote.

L'unica occorrenza di "blocco" nel testo si riferisce al blocco amministrativo del cliente, non a blocchi di un editor:
- riga 751: "No, anche il blocco provoca."
- riga 1053: "Vedi che qua suddividevano il blocco del cliente e il blocco dell'assistenza."

---

## Link interni a entita' del dominio

Nessuna specifica diretta su un meccanismo di link / mention. La trascrizione descrive pero' le **entita'** che andranno collegate in Genius (utili per progettare in seguito un sistema di reference):

- **licenza / LDK** come discriminante stabile (riga 581-583): "Quindi tu devi avere una discriminante che non cambia mai. E' la LLDK. E' la licenza."
- **cliente, impianto, commessa, contratto** (riga 1123): "Quindi una serie di informazioni che mi servono che sono il cliente, l'impianto, il problema, il motivo..."
- **ticket** (riga 1133): "quel ticket diventa univoco per quella richiesta e si aggiorna automaticamente sulla base del processo"
- **car plan** in tre modalita' base / essenziale / enterprise (riga 901): "Quindi il car plan c'ha tre modalita', uno base, uno essenziale e uno enterprise."

L'esigenza generica di "ricerca veloce" e' espressa in:
- riga 937-939: "Quindi l'usabilita' del nostro amico che deve fare assistenza, sia dal punto di vista di assistenza, ma anche dal commerciale, e' quello di ricercare velocemente l'informazione che trova."
- riga 941: "Quindi e' solo una questione di filtro."
- riga 765: "E in questo modo tu hai anche una ricerca scolastica, cioe' una riga per l'impianto."

Nessuna indicazione su come si selezioni il riferimento (barra di ricerca con filtro per tipo, suggerimenti, popover): il meeting non tocca l'argomento.

---

## Tab in-app

Nessuna specifica fornita. Non sono menzionati: tab persistenti, mantenimento dello stato (scroll, form, dati), riordino dei tab, apertura di un nuovo tab al click su link interno.

L'unica occorrenza vagamente correlata e' generica (riga 17): "si, forse aprire le cose, capire dove e dove sono le informazioni necessarie" — riferita all'apertura di "cose" nel gestionale, non a un sistema di tab.

---

## Persistenza & autosave

Nessuna specifica fornita su autosave, formato di salvataggio del contenuto (JSON / Markdown / HTML), versioning delle pagine, storage DB.

L'unico riferimento a "versioni" e' la frase finale (riga 1612): "Ci sono delle versioni?" — pronunciata a fine riunione e non sviluppata.

Riferimenti a "stato" (riga 95-1098) sono tutti relativi allo stato di impianti, clienti, collaudi — non allo stato di documenti/note.

---

## Privacy & condivisione

Nessuna specifica fornita su privacy delle note (private al singolo utente), condivisioni, permessi di lettura tra utenti, ruoli.

Solo riferimenti laterali a:
- **documentazione di progetto su Confluence** (riga 1457): "noi comunque a livello di documentazione di questi incontri con loro abbiamo gia' fatto fatto la pagina Confluence e cosi' via. No, la domanda che ti ho fatto io e' se facciamo la pagina Confluence. Per me si'"
- necessita' di una **figura ibrida** che traduca la documentazione tecnica per non-tecnici (riga 1460): "Che partendo dalla documentazione del tecnico la renda fruibile a persone come Righetto e Cistaro."

Questi non sono pero' requisiti per pagine personali Notion-style: si parla di documentazione del progetto Genius esternamente al prodotto.

---

## Toolbar

Nessuna specifica fornita. Non sono menzionati: bottoni di formattazione, Bold / Italic / Underline / Strike, allineamento, colori, font.

---

## UX (full-width, dark mode, scorciatoie tastiera)

Nessuna specifica fornita. Non sono menzionati: full-width, dark / light mode, tema, scorciatoie da tastiera.

L'unico riferimento all'usabilita' e' generale e si riferisce alla velocita' di lookup dei dati clienti/impianti, non a UX dell'editor (righe 923-925): "A livello di logica, secondo me, da migliorare... No, l'usabilita'. All'usabilita'. Ah no, l'usabilita' questo trova voi."

---

## Riferimenti residui al concetto "note" e "tabelle"

Per completezza, queste sono le uniche occorrenze di "note", "tabelle", "appunto" nel testo, e **non** corrispondono a specifiche di pagine personali:

- riga 703-707 (campo note dell'anagrafica NAV con elenco impianti): "A un certo punto, vedi qua nelle note, ci sono gli impianti. ... Eh, tipo io quelle cose li', le note, ma le note non si possono gestire in maniera diversa."
- riga 956-966 (posizione netta contro i campi note di tipo testo libero):
  - "Allora, il campo note ti aiuta un sacco."
  - "Evitate i campi note, grazie."
  - "No, il campo note quello che e' stato gestito, quello che non era gestito, era il campo libero."
  - "Il campo note in un software normale non dovrebbe esistere."
- riga 502 e 1325 ("tabelle" / "tabella"): si riferiscono sempre a tabelle dati del DB / NAV, non a blocchi tabella di un editor.

---

## Riferimento a mock-up

Righe 1509-1530: i mock-up del prodotto sono in produzione con **Visily** (intelligenza artificiale che genera mock-up via prompt sotto forma di sole immagini, non interagibili). Non e' Figma, non e' Blazor. Non vengono mostrati nel meeting mock-up specifici di pagine personali / editor / tab.

- riga 1518: "E' un'altra intelligenza artificiale che crea dei mock-up attraverso un prompt, pero' attraverso solo immagini, non sono interagibili come per esempio..."

---

## Conclusione

Per il dominio "pagine personali Notion-style / editor / tab / navigazione" la riunione del 7 maggio 2026 **non fornisce specifiche utilizzabili**. Le decisioni di design su:

- editor rich-text e blocchi
- slash menu, bottone `+`, mention `@`
- toolbar di formattazione
- meccanismo di link interni a entita' (licenza, cliente, impianto, ticket, anomalia, careplan, backup, file, utente)
- sistema di tab in-app con persistenza di stato
- autosave, versioning, formato di storage
- privacy / condivisione / permessi
- preview, export, stampa
- UX (full-width, dark mode, scorciatoie da tastiera)

dovranno essere raccolte da altre fonti (riunioni precedenti / successive, mock-up Visily di Lorenzo, specifiche scritte separatamente). Nessuna parte di questa trascrizione vincola tali scelte.
