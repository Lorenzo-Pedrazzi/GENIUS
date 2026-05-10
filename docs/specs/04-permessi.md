# 04 - Ruoli, Permessi, Sicurezza

Fonte: trascrizione `docs/Riunione-2026-05-07.txt` (07/05/2026, durata 1:04:43).

> AVVERTENZA: La riunione del 07/05/2026 NON contiene una specifica strutturata di ruoli/permessi.
> Il tema "ruoli applicativi GENIUS" non e' stato affrontato esplicitamente. Quanto segue estrae
> SOLO i riferimenti effettivi a reparti aziendali, blocchi e workflow autorizzativi presenti
> nella trascrizione. Non sono inventati ruoli o permessi.

---

## 1. Matrice ruoli e permessi (per come emergono dalla trascrizione)

I "ruoli" citati sono REPARTI / FIGURE AZIENDALI, non profili applicativi formalizzati.

| Ruolo / Figura | Riferimento testuale | Cosa fa (da trascrizione) |
|---|---|---|
| Amministrazione | "interessera' l'amministrazione riguardo al fatto di rinnovo dei contratti di assistenza" (riga 7-8); "l'amministrazione ha questi" [solleciti] (riga 186-188); "E' l'amministrazione che lo blocca" (riga 1073) | Rinnovo contratti, gestione solleciti, BLOCCO cliente |
| Commerciali | "interessera' magari i commerciali perche' i solleciti" (riga 8-9); "il commerciale vende un ordine" (riga 309-310); "loro vogliono vedere i commerciali e questi sono stati aggiunti qua per cercare di dare il minimo di strumento per poter gestire la scadenza dei canoni" (riga 785-786) | Vendita ordini/contratti; visibilita' scadenze canoni cartografici |
| Assistenza (chi fa assistenza / Tecnico) | "interessera' chi fa assistenza" (riga 9); "l'usabilita' del nostro amico che deve fare assistenza" (riga 937); "il tecnico che lo gestisce e le informazioni del tecnico tornano indietro a chiudere e a corroborare di informazioni il ticket" (riga 1135-1136) | Esegue ticket, registra ore, completa info ticket |
| Service Manager (Management Service) | "viene gestito dovrebbe essere gestito da un management service che lo assegna al tecnico" (riga 1119-1120); "quel ticket viene gestito dal service manager che lo assegna al tecnico" (riga 1134-1135); "Poi io voglio avere un manager service" (riga 1492); "non serve un tecnico per fare il manager service... e' una persona gestionale" (riga 1496-1497) | Assegna ticket al tecnico (ruolo orchestratore, NON tecnico) |
| Front line (risposta telefonica) | "rispondo al telefono, apro il ticket" (riga 1118-1119); "Chi riceve la richiesta apre il ticket" (riga 1122) | Apertura ticket: cliente, impianto, problema, motivo; verifica contratto attivo |
| Produzione | "non e' ne' il commerciale, ne' la produzione, ne' il comune" (riga 1074); "non sono riuscito a chiedervi voi alla produzione cosa vi interessa del sito" (riga 1578-1579) | Citata ma senza permessi definiti in questa riunione |
| Post-vendita | "E' il post vendita. E' la trasformazione. E' quando io l'ho venduto" (riga 557-559) | Citato in passaggio; nessun permesso esplicito |
| Amministratore Delegato | "quando si arriva al nero vuol dire che e' stato coinvolto l'amministratore delegato e per riattivare il cliente oltre a pagare quello che non ha pagato c'e' la tangente" (riga 1086-1088) | Sblocco escalation livello "nero" sui clienti bloccati |
| Service esterni | "al personale di elettroondata, ai service esterni" (riga 1178) | Inseriscono ore di assistenza (insieme ai tecnici interni) |
| Cliente | "non e' bloccante pero' e' un warning che ti esce... arriva sia al cliente che a noi" (riga 160-166); "il contratto di assistenza non sara' piu' quello di Petrolossi" (riga 679) | Riceve warning scadenza contratto |

I ruoli "Admin (applicativo)", "Viewer", "Cliente come utente del portale" NON sono nominati
nella trascrizione del 07/05/2026.

---

## 2. Dati sensibili e visibilita'

Non e' presente una specifica esplicita "campo X visibile a ruolo Y". Cio' che emerge:

- Bilanci / fatturati / prezzi / margini / costi interni: NON menzionati nella riunione.
- Vista Cliente: NON specificata. La trascrizione cita solo che il cliente RICEVE warning di scadenza contratto (riga 162-166). Nessuna definizione di "cosa vede / cosa non vede".
- Credenziali tecniche: NON menzionate.
- Grado di affidabilita' cliente: presente nel gestionale attuale ma RIGETTATO da Leonardo per GENIUS - "Che cazzo, non serve a me" (riga 1097); "Ha pagato? C'ha l'assistenza? Esatto" (riga 1103).
- Stato del cliente: deve arrivare a GENIUS dal gestionale (TSE) - "Da gestionare. Da te a se'. Perche' c'e' anche in te a se'. Pero' se non c'e' in te a se', non lo so" (riga 1031-1034).

---

## 3. Workflow autenticazione

Active Directory + fallback locale: NON menzionati nella trascrizione del 07/05/2026.
Nessuna discussione su login, SSO, password, MFA.

Unico riferimento ad "API"/"licenze" applicative riguarda Team System: "Per usare Team System
ci vuole le licenze, no?" (riga 1278-1279) - NON e' un meccanismo di autenticazione GENIUS.

---

## 4. Blocchi e disabilitazioni

### 4.1 Cliente bloccato

Riferimento: righe 1023-1088.

- Trigger: "Quando in nave fu bloccato il cliente" (riga 1027); "Quando il cliente ha fatto due risoluti... c'e' un'offerta in corso, per cui lo stato adesso e' bloccato" (riga 1042-1044).
- Conseguenze: "quell'offerta non va avanti, assistenze su quegli impianti, anche se lui ha pagato il contratto di assistenza, non vanno avanti" (riga 1045-1046); "Se avessi del materiale da spedire non lo spedisci... Cioe' si blocca l'attivita'" (riga 1047-1049).
- Eccezioni non garantite: "anche se lui ha pagato il contratto di assistenza, non vanno avanti".
- Chi blocca: "E' l'amministrazione che lo blocca. Non e' ne' il commerciale, ne' la produzione" (riga 1073-1074).
- Regola (bonifico): "Se e' con bonifico bancario aspetto una settimana, due settimane, tre settimane, quattro settimane, due settimane dopo di che blocco il cliente e faccio il sollecito" (riga 1077-1078).
- Regola (RIBA): "Se ho una ricevuta bancaria e ricevo l'insoluto blocco il cliente e faccio il sollecito" (riga 1079).

### 4.2 Sistema di alert escalation

Riferimento: righe 1080-1088.

Livelli citati: "alert gialla aranciola, gialla bianca, gialla azzurro... rosso nero".
- Livello "nero" = AD coinvolto, sblocco con pagamento dovuto + "tangente" (penale).
- "tangente... e' il fastidio di essere disturbato" (riga 1089).

### 4.3 Blocco cliente vs blocco assistenza

"qua suddividevano il blocco del cliente e il blocco dell'assistenza" (riga 1053). NAV
distingueva i due; per GENIUS la decisione finale sull'unificazione/separazione NON e'
chiarita nella trascrizione.

### 4.4 Impianto bloccato / Utente bloccato

NON menzionati esplicitamente. La trascrizione cita solo "cliente bloccato".

### 4.5 Licenza / contratto in scadenza

"non e' bloccante pero' e' un warning che ti esce" (riga 160-161). La scadenza del
contratto NON blocca operativamente l'iBatch lato cliente, ma genera warning verso cliente
e amministrazione (Noemi).

---

## 5. Audit / Log

Nessuna specifica esplicita di audit log applicativo.
Riferimenti collaterali alla tracciabilita':
- "ci deve essere un tracciamento temporale della assistenza" (riga 1143).
- "ci deve essere un tracciamento temporale di tutte le attivita' che sono state fatte" (riga 1144).
- Tracciabilita' e' richiesta a livello di TICKET (input/output, attivita' successive: riga 1141-1142),
  non come audit di accessi/modifiche utente.
- "non e' tracciata, non e' documentata, non e' proceduralizzata" (riga 1488) riferito alla
  gestione assistenza attuale - obiettivo: rimediare.

---

## 6. Multi-tenancy / Privacy / GDPR

- Multi-tenancy: NON menzionata. GENIUS e' un applicativo interno Elettrondata; non si parla
  di separazione fra clienti come tenant.
- Privacy / GDPR: NON menzionati nella riunione del 07/05/2026.
- Cessione licenza fra clienti: descritta la casistica funzionale (riga 645-687) - "il cliente
  puo' passare la licenza anche da un impianto all'altro" e cambia il cliente. Non sono
  esplicitati i vincoli di non-mescolanza dati storici.

---

## 7. Checklist per ruolo (basata SOLO su quanto detto)

### Amministrazione (Noemi, Marcella)
- [x] Rinnovo contratti di assistenza
- [x] Dashboard solleciti (Marcella)
- [x] Bloccare il cliente
- [x] Sbloccare il cliente (fino al livello rosso)
- [x] Decidere se rinnovare in base a feedback cliente

### Commerciali
- [x] Vendere ordini / contratti nuovi
- [x] Vedere scadenze canoni cartografici
- [ ] NON puo' bloccare cliente (esplicito riga 1074)

### Assistenza / Tecnico
- [x] Gestire ticket assegnati
- [x] Registrare ore (con vincolo: confluiscono nel sistema rilevazione ore - riga 1217)
- [x] Completare informazioni ticket
- [x] Vedere stato impianto, contratto attivo

### Service Manager
- [x] Assegnare ticket ai tecnici
- [ ] NON e' un ruolo tecnico (riga 1496-1497)

### Front line
- [x] Aprire ticket (cliente, impianto, problema, motivo)
- [x] Verificare presenza contratto di assistenza prima di rispondere

### Produzione / Post-vendita
- Permessi NON specificati nella riunione del 07/05/2026.

### Amministratore Delegato
- [x] Sblocco clienti escalati a livello "nero"

### Cliente
- [x] Riceve warning scadenza contratto
- Visibilita' di altri dati: NON specificata.

---

## 8. Gap rispetto alle domande del brief

I seguenti punti NON sono coperti dalla trascrizione e richiedono ulteriori riunioni / specifiche:

- Esistenza ed elenco completo dei ruoli applicativi (Admin, Viewer, Cliente-utente, ecc.).
- Permesso bilancio / fatturati / prezzi.
- Vista cliente (campi visibili / nascosti).
- Utente bloccato, impianto bloccato (solo cliente bloccato e' descritto).
- Active Directory + fallback locale.
- Permessi su campi sensibili (costi, margini, credenziali tecniche).
- Audit log applicativo (oltre tracciamento ticket).
- Multi-tenancy.
- Privacy / GDPR.

Da non inventare: queste aree devono essere oggetto di un incontro dedicato con il committente.
