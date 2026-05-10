# 03 - Contratti / Business / Operatività commerciale

> Angolo di lettura: **CONTRATTI / BUSINESS**
> Fonte: `docs/Riunione-2026-05-07.txt` (riunione 07/05/2026, durata 1:04:43)
> Scope: tipologie contrattuali, Care Plan, solleciti, rinnovi/cessioni, importazione da NAV, KPI, termini, pricing.

> Nota: la trascrizione è automatica e in molti punti frammentaria/imprecisa. Sotto si riportano solo le specifiche desumibili con ragionevole certezza, citando il timestamp.

---

## 1. Tipologie contrattuali

La trascrizione cita esplicitamente queste famiglie:

- **Contratti di assistenza** (oggi gestiti come personalizzazione interna a NAV).
- **Contratti di manutenzione**.
- **Licenze di aggiornamento**.
- **Canoni cartografici** (cartografia / DPS).
- **Contratto a ore** (pacchetto ore di assistenza prepagate).
- **Assistenza del costruttore** (tipologia "praticamente aperta", senza scadenza definita).
- **Contratto base** (con un anno compreso).
- **Care Plan Protection (CPP)** in tre livelli: **Base, Essential (essenziale), Enterprise**.

Citazioni:
- [0:24:35 -> 0:24:40] "Abbiamo parlato di contratti di assistenza, contratti di manutenzione e licenze di aggiornamento."
- [0:27:43 -> 0:27:50] "vogliono una lista di tutti i contratti dato in pianto, un cliente, una licenza, un contratto di aggiornamento. Ci sono i contatti di assistenza, 7 giorni su 7."
- [0:28:01 -> 0:28:08] Causali standard: "Automazioni, upgrade, hardware, software, ricambi e servizi". Le tipologie di contratto sono **figlie della causale "Servizi"**.
- [0:29:25 -> 0:29:37] "un contratto che ha un anno compreso, quello base, l'assistenza del costruttore che è un contratto che praticamente è aperto. Vabbè a questi si aggiungono il car plan base, essenziale, enterprise."

**Caso limite**: la trascrizione non menziona mai esplicitamente le opzioni A/B/C, né una matrice 11×3 di responsabilità, né i 9 servizi inclusi nel Care Plan, né allegati A/B/C/D/E. Tali specifiche **non sono presenti** in questo verbale → vedere "Decisioni rimandate".

---

## 2. Care Plan Protection (CPP)

Quanto presente:
- 3 livelli: **Base / Essential / Enterprise** (anche citati come "base, internet avanzata" — possibile errore di trascrizione) [0:29:59 -> 0:30:05].
- Ogni livello CPP è una licenza di gestione del contratto di manutenzione [0:30:09 -> 0:30:14] "la licenza della gestione del contratto di manutenzione".
- Ogni tipologia di servizio (figlio della causale "Servizi") porta **informazioni proprie** da riportare oltre a chi/con/quando: ad esempio lo **stato** [0:30:36 -> 0:30:44].
- Per il CPP è prevista la **digitalizzazione di un rapportino di collaudo** [0:33:15 -> 0:33:30]: "abbiamo pensato anche, a detta di quello che dobbiamo fare per il contratto di manutenzione del CPP, in sede di collaudo, di digitalizzare una specie di rapportino".
- Il rapportino digitale serve anche fuori dal CPP, su tutte le automazioni [0:33:42 -> 0:33:47].

**Casi limite / non specificati**: matrice responsabilità, opzioni A/B/C, allegati e i 9 servizi non sono trattati nella riunione.

---

## 3. Rinnovi & cessione licenza

### Rinnovo
- Sull'**LDK** è scritta la data di scadenza annuale del contratto [0:06:41 -> 0:06:55]: "abbiamo messo la data della scadenza annuale del contratto dentro l'LDK, legata alla licenza... quando sta per scadere iBatch dice 'guarda che ti sta per scadere il contratto'".
- Al rinnovo **non si aggiorna** l'LDK; serve solo come warning preventivo non bloccante [0:06:58 -> 0:07:14].
- Alla scadenza, il warning arriva sia al cliente che a Elettrondata; Noemi/amministrazione raccolgono il feedback se rinnovare o no [0:07:14 -> 0:07:30].
- **Su ogni rinnovo cambia il numero del contratto e cambia la commessa di riferimento** [0:13:42 -> 0:13:48]: "cambia anche il numero. Quindi la commessa cambia sempre. Roberto andava a cambiare la commessa di riferimento e la scadenza."
- L'unico **invariante** è la **licenza (LDK)** [0:15:38 -> 0:16:01]: "Tu devi legare la licenza. È l'unica cosa che non cambia. ... La cosa che non cambia è quella che è associata a quell'impianto e solo a quell'impianto."
- Si propone di introdurre un **"contratto origine"** per garantire continuità storica analoga alla "commessa origine" [0:16:10 -> 0:16:22] (oggi non esiste).
- Per clienti multi-impianto (es. Heidelberg, In.Cam con 116 impianti) un singolo ordine/commessa cliente può generare **N DCA** (uno per impianto) puntanti tutti allo stesso ordine di vendita [0:22:31 -> 0:22:48].

### Cessione
- Caso: cliente cede impianto + licenza ad altro cliente [0:18:18 -> 0:18:31] "Se un cliente cede l'indicato e cede la licenza... Gli passa tutto, solo che dopo noi dobbiamo continuare a dire al cliente di ritornare l'assistenza."
- La licenza resta la stessa ma cambia cliente / impianto / contratto associato [0:19:32 -> 0:20:22].
- Workflow: **interruzione contratto attuale + apertura nuovo contratto** [0:18:34 -> 0:18:38] "sarà l'interruzione del contratto attuale e il rinnovo del contratto."
- L'operazione sarà **semi-automatica**: arriva il dato in automatico, ma la cessione si caccia dentro a mano [0:18:43 -> 0:18:50].

### Storno / commessa di riferimento
- La **commessa del contratto** è diversa dalla **commessa origine dell'impianto** (che è chiusa) [0:16:36 -> 0:16:43]; le ore di assistenza si imputano alla commessa del contratto attivo [0:16:31 -> 0:16:36].

---

## 4. Solleciti & pagamenti — blocco cliente

- Owner solleciti: **Marcella** (amministrazione). Richiede una **dashboard solleciti** [0:07:31 -> 0:07:45].
- Stati di alert progressivi (gerarchia colori): **gialla → arancio → rossa → nera** [0:37:16 -> 0:37:33]: arrivati al "nero" è coinvolto l'AD; per riattivare il cliente serve pagare l'arretrato + "tangente" (penale per il fastidio amministrativo) [0:37:29 -> 0:37:46].
- Regola amministrativa standard:
  - **Bonifico bancario**: si attendono ~2 settimane dopo scadenza fattura, poi blocco cliente + sollecito [0:36:50 -> 0:37:00].
  - **Ricevuta bancaria**: all'**insoluto** scatta blocco + sollecito [0:37:00 -> 0:37:07].
- Solo l'**amministrazione** può bloccare un cliente — non commerciale né produzione [0:36:46 -> 0:36:50].

### Blocco cliente vs blocco assistenza
- Esistono due blocchi distinti [0:36:09 -> 0:36:18] "Vedi che qua suddividevano il blocco del cliente e il blocco dell'assistenza."
- Cliente con contratto di assistenza pagato può comunque essere bloccato se ha altre commesse insolute [0:35:20 -> 0:35:34]: "perché un cliente dovrebbe essere bloccato se ha pagato il contratto di assistenza? Perché ha un'altra commessa in essere e non ha fatto il pagamento."
- Effetti del blocco: niente offerte avanti, niente assistenza, niente spedizioni materiale [0:35:50 -> 0:36:05].
- Lo stato "cliente bloccato" deve arrivare a Genius **dal gestionale** (NAV/TSE oggi, futuro sostituto domani) [0:35:00 -> 0:35:13].
- È esplicitamente **escluso** dallo scope di Genius: "grado di affidabilità del cliente / CRM" [0:38:31 -> 0:39:11] "non ci serve a niente... CRM... ma l'assistenza non viene fatta un cazzo, vuol dire ha pagato? c'ha l'assistenza? Esatto."

> La trascrizione **non specifica**: quante volte si manda il sollecito, con quale canale (email/PEC/raccomandata), quali allegati, tempistiche per cliente Italia vs estero.

---

## 5. Workflow ordine vendita → commessa → TSE → NAV → contratto

[0:09:48 -> 0:11:10] flusso descritto:
1. **Commerciale vende un ordine** (anche per contratto nuovo è un ordine di vendita).
2. **Ordine → commessa**: stesso numero/codice, archivi separati.
3. Ordine e commessa **passano in automatico su TSE** per l'iter contabile (anticipo, evasione, fatturazione al pagamento).
4. **Manualmente** in NAV (oggi) si crea un **contratto** (es. 1226 CA) scegliendo:
   - cliente (anagrafica),
   - commessa,
   - **modello contratto** (tipologia: canone cartografia, DPS, ecc.).
5. Il numeratore del contratto è interno a NAV.

**Limite attuale**: in TSE non esistono i contratti di assistenza; è una personalizzazione NAV [0:02:49 -> 0:03:01]. La commessa in TSE può non avere il riferimento contratto [0:08:09 -> 0:08:23] "molte sono in un magazzino, quindi tu non hai manco il cliente, tu non hai l'informazione del contratto di assistenza".

**Decisione**: spostare interamente la gestione contratti su Genius (database Genius, non TSE) [0:14:23 -> 0:14:31] "Partire da un contratto, da gestire il contratto, trasferirlo da NAPA a Genius, ma migliorandone la funzione della data. Questo è il database di Genius, non la TSE."

---

## 6. Importazione da NAV / TSE — retro-compatibilità

- Approccio: **prendere le tabelle NAV** (strutture, tipologie, modelli contratto) e ricrearle su Genius [0:13:00 -> 0:13:18] "si può prendere la grafica... ci sono le tabelle, i code... le strutture... in seconda delle nostre esigenze, dei nostri limiti."
- Serve **analisi maschera per maschera, campo per campo** prima di importare [0:53:04 -> 0:53:14] "apre la maschera, campo per campo, capire che cos'è, cosa ci serve e qual è il modo da fare. Importarla abominamente non è... no!"
- La base minima da migrare: **numero del contratto, commessa di riferimento** [0:53:19 -> 0:53:25].
- L'unica retrocompatibilità necessaria è **sull'output** dei sistemi attuali [0:52:46 -> 0:52:55]: "L'unica retrocompatibilità sono sull'output che ti vengono fuori da quello che usiamo adesso."
- Anagrafiche clienti: si prendono da TSE [0:06:05 -> 0:06:08].
- Esiste un sostituto futuro di NAV già scelto ma non comunicabile, dotato di API per Genius [0:48:43 -> 0:49:01].

---

## 7. Reportistica / KPI per cliente

Esigenze citate:
- **Dashboard solleciti** (Marcella) [0:07:35 -> 0:07:45].
- **Dashboard per cliente**: per ogni cliente i suoi impianti, le assistenze fatte, in cascata [0:43:47 -> 0:43:58] "mi piacerebbe avere poi la dashboard principale dove per cliente vedi i suoi impianti, le assistenze che le abbiamo fatto e tutto così in cascata."
- **Storico ore di assistenza per impianto/anno**: ricavabile dalla commessa contratto, "negli ultimi cinque, sei anni quanta assistenza hai dato per anno" [0:16:43 -> 0:16:54].
- **Stato impianto + esito collaudo** per ogni cliente/impianto, derivato dal rapportino digitale [0:33:53 -> 0:34:11].
- **Ore residue su contratto a ore** [0:32:39 -> 0:33:15]: "Hanno comprato dieci ore di assistenza... il contratto mi deve dire anche che le ore rimanenti sono due... ho rapportini per tre ore e nel mercato per me rimangono due."
- Heartbeat iBatch in dashboard: versione, stato PLC, online/offline [0:05:29 -> 0:06:01].
- Le ore consumate confluiscono nel sistema di rilevazione ore-per-commessa-per-dipendente esterno (non dentro Genius) [0:48:00 -> 0:48:09].

---

## 8. Termini contrattuali

Quanto detto:
- **Durata**: contratto base con "un anno compreso" [0:29:18 -> 0:29:32].
- **Scadenza annuale** scritta nell'LDK [0:06:41 -> 0:06:46].
- **Assistenza del costruttore**: contratto "praticamente aperto" (senza fine) [0:29:25 -> 0:29:32].
- **Assistenza 7 giorni su 7** menzionata come tipologia [0:27:43 -> 0:27:50].
- Avviso preventivo di scadenza generato da iBatch al cliente [0:06:48 -> 0:07:02].

**Decisioni rimandate** (vedi sezione finale): durata standard, rinnovo automatico/tacito, preavviso disdetta in giorni, foro competente, clausole estero, IVA, lingue contratto.

---

## 9. Pricing & listini

La trascrizione **non contiene** specifiche su:
- listini per livello CPP,
- sconti,
- prezzi orari assistenza,
- differenze pricing Italia / UE / extra-UE.

Unico riferimento implicito: i contratti a ore sono **prepagati a pacchetto** ("hanno comprato dieci ore di assistenza") [0:32:42].

---

## 10. Decisioni rimandate (open issue)

1. **Matrice responsabilità 11×3**, opzioni **A/B/C**, **9 servizi inclusi**, **allegati A/B/C/D/E** del Care Plan: non discussi nella riunione.
2. **Contratto origine**: idea espressa ma da definire (analogo della "commessa origine") [0:16:10 -> 0:16:22].
3. **Termini contrattuali standard**: durata, rinnovo tacito, preavviso disdetta, foro, lingue.
4. **Differenze clienti italiani / europei / extra-europei**: non trattate.
5. **Pricing & listini**, sconti, condizioni di pagamento per tipologia: non trattati.
6. **Solleciti**: numero, canali (PEC/email/raccomandata), allegati, scadenze precise oltre alla regola "2 settimane dopo bonifico / insoluto ricevuta bancaria".
7. **Modello dati cliente multi-impianto**: come associare un singolo ordine cliente a N DCA per N impianti — logica da raffinare [0:22:31 -> 0:23:39].
8. **Tabelle NAV da migrare**: l'inventario campo-per-campo è ancora da fare [0:53:04 -> 0:53:33].
9. **Rapportino digitale collaudo CPP**: struttura del form digitale non ancora definita [0:33:20 -> 0:34:11].
10. **Ore di assistenza vs cartellino dipendente**: separazione netta confermata, ma il flusso "Genius → sistema rilevazione ore esterno" via API è da progettare [0:48:00 -> 0:50:29].
