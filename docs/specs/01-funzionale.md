# Specifiche GENIUS - Angolo FUNZIONALE / UX / Flussi utente

Fonte: `docs/Riunione-2026-05-07.txt` (riunione del 07/05/2026, durata 1:04:43).
Partecipanti identificabili dal contesto: Leonardo (sponsor/visione), Enrico (gestionale/processi), Lorenzo (sviluppo, in remoto), Vania, Noemi (amministrazione/rinnovi), Marcella (solleciti), tecnici assistenza.

---

## 1. Perimetro generale dell'applicativo "Genius"

- Nome provvisorio: "Genius" (non definitivo). `(00:05:09) "Leonardo l'ha rinominato Genius"`.
- Sostituisce la gestione contratti di assistenza oggi su NAV: `(00:14:23) "Partire da un contratto, da gestire il contratto, trasferirlo da NAPA a Genius"`.
- NON deve essere un gestionale completo: `(00:51:39) "è un applicativo di fianco per la gestione delle assistenze collegate ai contratti attivi"`.
- Coinvolge: amministrazione (rinnovi), commerciali (solleciti), assistenza tecnica, postvendita, produzione (parzialmente).
- Si collega via API al gestionale TSE (anagrafiche/commesse) e al sostituto futuro di NAV (rilevazione ore). `(00:48:57) "mettici anche un'API a cui si può collegare a Genius"`.

## 2. Gestione licenze EBATCH (già previsto)

- Generazione licenza iBatch iniziale.
- Aggiornamento licenza iBatch.
- Monitoraggio iBatch via heartbeat: ogni iBatch venduto invia al server tramite API: `(00:05:42) "versione, stato, PLC, stato iBatch... un heartbeat, una pulsazione ogni tanto"`.
- Dashboard impianti online con versione e stato.
- Pull degli aggiornamenti: `(00:06:21) "iBatch chiede al server: hai un aggiornamento da darmi per l'LDK o altro"`.
- LDK contiene la data di scadenza del contratto, non bloccante: `(00:07:14) "non è bloccante, però è un warning che ti esce... arriva sia al cliente che a noi"`.

## 3. Gestione contratti (migrazione da NAV a Genius)

- Tipologie da gestire: assistenza, manutenzione, licenze di aggiornamento, canoni cartografici, contratti a ore, CarePlan (Base, Essenziale/Internet, Enterprise/Avanzata). `(00:29:01) "tre modalità base, internet avanzata"`.
- Creazione nuovo contratto manuale con: numeratore automatico, modello/tipologia, cliente (anagrafica), commessa di riferimento (commessa contratto, NON commessa origine impianto). `(00:16:29) "Questa è la commessa relativa al contratto... le ore le devo dare a segnare lì"`.
- Rinnovo: cambia numero contratto e commessa, cambia scadenza. Discriminante stabile = numero LDK/licenza. `(00:15:58) "È la LLDK. È la licenza. Basta."`.
- Introdurre concetto di "contratto origine" (non esiste oggi in NAV): `(00:16:14) "Ci vorrebbe un contratto origine anche per i contratti"`.
- Supporto multi-impianto: contratti con N impianti sotto una stessa commessa cliente. `(00:22:35) "potrebbe essere che io ho più contratti con una sola commessa"`. Una riga per impianto in lista (vista "scolastica"). `(00:23:48) "una ricerca scolastica, cioè una riga per l'impianto"`.
- Cessione licenza tra clienti: chiusura contratto vecchio + apertura nuovo, semi-automatico. `(00:18:46) "sarà semi-automatico"`.
- Contratto a ore: gestire ore acquistate, ore consumate, ore rimanenti come campi tipizzati (NON come testo libero in note). `(00:32:43) "Hanno comprato dieci ore di assistenza... il contratto mi deve dire anche che le ore rimanenti sono due"`.
- Stato contratto: campo dedicato (visualizzazione lista).

## 4. Anagrafica cliente / impianto

- Anagrafica cliente importata da TSE.
- Vista per impianto con codice, dotazioni, evoluzioni: `(00:31:49) "la gestione cliente impianto, dove per impianto avrà codice di evoluzioni"`.
- Stato cliente "bloccato" replicato da TSE/gestionale (l'amministrazione blocca per pendenze di pagamento). `(00:35:06) "Da gestionale. Da TSE."`.
- Sistema alert a livelli colore (giallo -> arancio -> rosso -> nero, dove nero = AD coinvolto): `(00:37:23) "rosso nero che quando si arriva al nero vuol dire che è stato coinvolto l'amministratore delegato"`.
- Distinguere blocco cliente vs blocco assistenza: `(00:36:15) "qua suddividevano il blocco del cliente e il blocco dell'assistenza"`.
- ESCLUSO: campo "grado di affidabilità" replicato da NAV. `(00:38:32) "Che cazzo, non serve a me"`.
- Dashboard cliente "a cascata": cliente -> impianti -> assistenze fatte. `(00:43:54) "dashboard principale dove per cliente vedi i suoi impianti, le assistenze che le abbiamo fatto e tutto così in cascata"`.

## 5. Solleciti / dashboard amministrazione (Marcella, Noemi)

- Dashboard solleciti basata sul DB Genius (anagrafiche da TSE, scadenze contratti da Genius). `(00:07:46) "la dashboard dei Solleciti su quale data lavora? sulla base dati di Genius"`.
- Notifica scadenza contratto: warning a cliente + a interno (Noemi/amministrazione) + feedback "rinnovo / non rinnovo".
- Gestione rinnovi annuali con elenco impianti precompilato dopo prima manuale.

## 6. Sistema ticket assistenza (sostituto Teleassist)

Tre livelli operativi (Leonardo): `(00:41:14) "Risposta telefonica, gestione del ticket, assegnazione al lotto"`.

- **Apertura ticket** (front line): cliente, impianto, problema, motivo. Verifica automatica presenza contratto attivo: `(00:41:51) "La prima cosa da fare: c'ha il contratto di assistenza? Sì allora ti rispondo"`.
- **ID ticket univoco** che si auto-aggiorna lungo il processo.
- **Assegnazione al tecnico** da parte del Service Manager (figura gestionale dedicata, NON tecnico ad interim): `(01:01:03) "Non serve un tecnico per fare il manager service"`.
- **Chiusura/feedback dal tecnico** che corrobora il ticket con info finali; ticket può evolvere in intervento.
- **Tracciamento temporale** di tutte le attività sul ticket: `(00:43:43) "tracciamento temporale di tutte le attività che sono state fatte"`.
- Integrazione con rilevazione ore (vedi §7).

## 7. Rilevazione ore

- Nel ticket il tecnico digita le ore di assistenza con commessa già nota.
- Genius NON è il sistema di rilevazione ore aziendale: `(00:45:19) "Il posto per fare la rilevazione delle ore è il cartellino del dipendente"`.
- Genius INVIA in output le ore al sistema di rilevazione (sostituto NAV - già previsto, non rivelabile). `(00:49:34) "Genius mandi i dati a questa applicazione esterna"`.
- Modalità inserimento: timer "inizio attività / fine attività" per evitare cazzeggio. `(00:53:46) "Inizio attività, fine"`.
- Obiettivo: analisi economica delle commesse, NON giustificazione 8 ore. `(00:55:55) "non me ne frega un cazzo... in queste 40 ore alla settimana devo sapere dove hai lavorato sulle commesse"`.

## 8. Collaudo digitale

- Digitalizzare il rapportino di collaudo (oggi cartaceo). `(00:33:30) "in sede di collaudo, di digitalizzare una specie di rapportino"`.
- Compilato da chi fa collaudo (service esterni o interni, anche su automazioni non-iBatch).
- Stato collaudo per cliente/impianto: "OK", info impianto, dati impianto.
- Censimento anche impianti "ideali" (non gestiti, solo informativi).

## 9. Note / campi liberi - regola UX

- Evitare campi note in stile NAV: `(00:32:30) "Evitate i campi note, grazie"`.
- Strutturare i dati in campi tipizzati (esempio: ore, scadenze, stato).

## 10. Documentazione progetto interna

- Genius può ospitare una commessa interna del progetto, con cartella di progetto: oggetto, finalità, obiettivi, tempistiche, risultati. `(00:58:12) "voglio avere una cartella di progetto"`.
- Documentazione fruibile a non-tecnici, compilata da figura ibrida (non solo tecnico). `(01:00:51) "Deve essere fatto da una figura ibrida"`.

## 11. Mock-up e prototipazione

- Mock-up in corso con Visily (via Y), solo immagini non interagibili.
- Lavoro in itinere, presentazione mock-up delineato successivamente.

---

## Punti aperti

- Flusso operativo specifico della **produzione** sul sito: non raccolto in questa riunione (Lorenzo lo chiede a fine riunione, rimandato). `(01:03:33) "non sono riuscito a chiedervi voi alla produzione cosa vi interessa del sito"`.
- Nome definitivo del prodotto (Genius è provvisorio).
- Mappatura completa campi NAV -> Genius da analizzare maschera per maschera, NON import bulk: `(00:53:04) "apri la maschera, campo per campo, capire che cos'è"`.
- Modello dati per multi-impianto su singolo contratto (riga per impianto vs tabella cantieri annidata).
- Gestione automatismi su cessione licenza (passaggio cliente A -> cliente B).

## Decisioni rimandate

- Quale sistema sostituirà NAV per cartellini/ore: deciso ma non comunicabile in riunione. `(00:48:48) "C'è già. Ma non si può dire"`. Genius dovrà comunque integrarsi via API.
- Tabelle/causali NAV da migrare: si parte dalle causali esistenti (Automazioni, Upgrade, Hardware, Software, Ricambi, Servizi) con il "servizio" come padre dei sotto-tipi contratto.
- Se la commessa interna progetto Genius vada gestita dentro Genius stesso (commessa autoreferenziale).
- Integrazione ticket -> intervento on-site (workflow di trasformazione non specificato).
- Analisi/migliorie di usabilità: rimandata a feedback diretto dei reparti dopo i mock-up.
