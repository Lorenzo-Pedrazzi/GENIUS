# GENIUS — Verifica gap: specifiche riunione 2026-05-07 vs codice

> **Confronto** tra `00-SPECIFICHE-UNIFICATE.md` e l'implementazione attuale in
> `src/EBatchConsole/`.
>
> Legenda: ✅ implementato · ⚠️ parziale · ❌ mancante · 🟣 over-engineering (implementato
> ma **non confermato** dalla riunione).
>
> Copertura globale stimata: **~68%** delle specifiche unificate.

---

## 1. Modelli dati

| Punto | Stato | Note |
|---|---|---|
| **LDK invariante** | ✅ | `Licenza.Ldk` (max 80) è chiave logica univoca a DB con indice. Non viene cambiato dai service di update. |
| **Contratto origine** | ❌ | Non esiste. `Contratto.Slug` è solo locale all'impianto. Nessun id stabile cross-rinnovi (proposta della riunione, rimandata). |
| **Commessa origine impianto** | ⚠️ | `Ordine.NumeroCommessa` modella la vendita, ma `Impianto` non ha un campo esplicito "commessa origine". Collegamento solo tramite `Licenza.OrdineId` (nullable). |
| **Commessa contratto distinta** | ⚠️ | `Contratto` NON ha `CommessaContratto` separato. Si presume legato via `Ordine`, ma non esplicito. |
| **Causale → Tipologia** | ⚠️ | Solo `Contratto.TipoCanonico` (`licenza\|assistenza\|manutenzione\|careplan`). Mancano causali esplicite (Automazioni / Upgrade / Hardware / Software / Ricambi / **Servizi**). Nessuna gerarchia in modello. |
| **Tipologie contratto (8 tipi)** | ⚠️ | 3 canoniche + CPP. **Mancano**: "Canoni cartografici", "Contratto a ore" (come tipo distinto), "Assistenza costruttore aperto", "Contratto base". |
| **Ore acquistate / consumate / residue** | ✅ | `Contratto.OreAssistenzaTotali`, `OreAssistenzaResidue` presenti. `ContrattiService.ScalaOreAssistenzaAsync()` decrementa. |
| **Care Plan Base/Essential/Enterprise** | 🟣 | **Over-engineering**: `CarePlan` implementa l'intero contratto Calcestruzzi Pippo v4 (matrice 11×3, 9 servizi, allegati A-E, checklist 12 step, report semestrale, KPI, 13 tabelle). La riunione cita solo i 3 livelli — niente A/B/C, niente 9 servizi, niente allegati. Da validare con cliente. |

---

## 2. Workflow contrattuali

| Punto | Stato | Note |
|---|---|---|
| **Cessione semi-automatica** | ✅ | `LicenzeService.UpdateAsync()` rileva cessione confrontando `ClienteSnapshotId` / `ImpiantoSnapshotId`, marca `Stato = "ceduta"`. **Manca** overlay UI di conferma manuale "il dato arriva, l'utente conferma". |
| **Rinnovo cumulativo bulk** | ✅ | `ILicenzeService.BulkRinnovaAsync()` salta licenze cedute, restituisce statistiche. UI `LicenzeAdmin.razor` con multi-select. |
| **Multi-impianto sotto commessa unica** | ✅ | `Licenza.Impianti` (CSV) supporta N impianti. |
| **Vista "riga per impianto"** | ⚠️ | Non c'è una pagina che renda esplicitamente "una riga per impianto sotto un contratto". `ContractFocus` mostra il contratto, ma non aggrega multi-impianto come da spec. |

---

## 3. Solleciti & blocco cliente

| Punto | Stato | Note |
|---|---|---|
| **Escalation 5 livelli colore** (giallo bianco/arancio/azzurro → rosso → nero) | ❌ | `Sollecito.Stato` è una stringa generica. Nessun enum dei 5 livelli, nessuna logica di escalation, nessun "nero" con AD coinvolto. |
| **Solo amministrazione blocca** | ⚠️ | `Cliente.Bloccato` + `MotivoBlocco` esistono. Le UI in `ClientiAdmin.razor` chiamano `BloccaAsync`. **Manca policy** esplicita che limiti il bottone ai soli ruoli `Amministrazione` / `Admin` (oggi è in pagina `[Authorize(Policy = "Admin")]` → solo Admin). |
| **Distinzione blocco cliente vs blocco assistenza** | ❌ | `Cliente.Bloccato` è un solo flag. Manca un secondo flag dedicato all'assistenza. |
| **Dashboard solleciti per Marcella** | ❌ | Nessuna pagina dedicata. Solo overlay sollecito puntuale dal contratto. |
| **Tangente / penale sblocco "nero"** | ❌ | Nessun modello, nessuna UI. |

---

## 4. Ticket & Teleassist

| Punto | Stato | Note |
|---|---|---|
| **3 fasi: Front line → Service Manager → Tecnico** | ⚠️ | `Ticket` traccia `ApertoDa`, `AssegnatoA`, `PresoInCarico`, `Completato`. **Service Manager NON è un ruolo applicativo** (manca in `Ruoli.cs`); l'UI `Planner.razor` ha lo step assegnazione, ma la policy "solo SM può assegnare" non c'è. |
| **Verifica contratto attivo all'apertura** | ❌ | `TicketService.CreateAsync()` non controlla che ci sia un contratto di assistenza attivo per il cliente/impianto. Solo genera il numero. |
| **Tracciamento temporale obbligatorio** | ✅ | Campi `Ts`, `PresoInCarico`, `Completato` presenti. |
| **Sostituire Teleassist legacy** | ✅ | `Planner.razor` + service esistono. |

---

## 5. Ore & cartellino

| Punto | Stato | Note |
|---|---|---|
| **Timer "inizio attività / fine attività"** | ❌ | `Ticket.OreUsate` è inserito manualmente. Nessun timer in UI. |
| **API output ore verso sistema esterno** | ❌ | `IIntegrationStubsService` ha `InviaOrdineANavAsync`, `InviaContrattoAssistenzaANavAsync`, ma **nessun** endpoint dedicato all'output ore verso il "sostituto NAV" / cartellino. |
| **Service esterni inseriscono ore** | ⚠️ | `Ticket.AssegnatoA` è una stringa libera, non un user reale. UI per service esterni mancante. |
| **Genius non gestisce cartellini** | ✅ | Coerente: nessuna pagina di rilevazione presenze. |

---

## 6. Collaudo digitale

| Punto | Stato | Note |
|---|---|---|
| **Pagina collaudo** | ✅ | `/impianto/{id}/collaudo` (`Collaudo.razor`). |
| **Vale per TUTTE le automazioni (non solo CPP)** | 🟣 | L'attuale form è agganciato al `CarePlan` (12 step E.1 + dichiarazione E.2). Per impianti senza CarePlan attivo non c'è la pagina (la riunione dice invece "su tutte le automazioni"). |
| **Rapportino digitale** | ✅ | E.1 + E.2 implementati. |
| **Censimento impianti "ideali" non gestiti** | ❌ | Tutti gli impianti devono avere un cliente; non c'è una modalità "informativa" per impianti che vediamo solo per censire. |

---

## 7. API REST

| Punto | Stato | Note |
|---|---|---|
| **Heartbeat iBatch → Genius** | ✅ | `/api/v1/heartbeat` GET + `ack/{op}` POST per 7 operazioni. |
| **Pull aggiornamenti LDK** | ⚠️ | Logica annidata nell'heartbeat (operazione `LdkUpdate`). Non c'è un endpoint separato `pull-update`; l'iBatch lo riceve dentro l'heartbeat. Funziona ma è meno chiaro. |
| **Output ore Genius → sistema esterno** | ❌ | **Completamente assente**. Nessun endpoint `/api/.../ore`, nessuna serializzazione. È una delle 3 API esplicite della riunione. |
| **Auth API impianti** | ✅ | JWT con LDK + numero commessa, 409 sessione, 429 rate limit, 403 no-contratto. |

---

## 8. Pagine & dashboard

| Punto | Stato | Note |
|---|---|---|
| **Dashboard impianti (heartbeat online/offline)** | ✅ | `Dashboard.razor` + `Sidebar.razor`. |
| **Dashboard cliente "a cascata"** | ✅ | Cascata Cliente → Impianti → info presente. |
| **Dashboard solleciti (Marcella)** | ❌ | Mancante. |
| **Vista contratto (riga per impianto)** | ⚠️ | Manca la vista esplicita aggregata. |
| **Pagina commessa progetto Genius** | ❌ | "Cartella di progetto: oggetto, finalità, obiettivi, tempistiche, risultati" — non implementata (le pagine personali Note ci si avvicinano, ma non sono pensate per documentazione condivisa di progetto). |

---

## 9. Esclusioni esplicite

| Punto | Stato | Note |
|---|---|---|
| **Niente campi note testo libero** | ✅ | Rispettato sui modelli core. Eccezioni accettabili: `Ordine.Note` (500 char), `Osservazioni` CPP, e **`Pagina.ContentJson`** (intere pagine personali, ma sono speculative). |
| **Niente "grado affidabilità cliente"** | ✅ | Non presente. |
| **Niente bulk import NAV** | ✅ | `IntegrationStubsService.ImportaContrattiDaNavAsync()` fa mapping campo per campo (DTO Nav → Contratto), non dump cieco. |
| **Genius non è un gestionale completo** | ✅ | Niente moduli contabili, fatturazione, magazzino. |
| **Genius non gestisce cartellini** | ✅ | Coerente. |

---

## 10. Pagine personali / Note / Tab — speculative

| Punto | Stato | Note |
|---|---|---|
| **Editor Tiptap, slash menu, link interni** | 🟣 | Implementati (`Note.razor`, `note-editor.js`, `IPagineService`, `NoteApiController`). **Non menzionati nella riunione.** Decisione di prodotto presa fuori riunione. Da validare col team commerciale. |
| **Tab in-app con stato persistente** | 🟣 | `TabHost.razor` + `RouteResolver` + `UserTab` entity. **Non menzionati.** |
| **Toolbar Word-like** | 🟣 | Implementata. Idem. |

> Queste feature sono **richieste tue** ben implementate, ma il commerciale potrebbe
> chiederti se sono prioritarie rispetto a quanto manca. Vale la pena confermarle.

---

## 11. Ruoli & permessi

| Ruolo da riunione | Implementato | Note |
|---|---|---|
| Amministrazione | ✅ | `Ruoli.Amministrazione`. |
| Commerciale | ✅ | `Ruoli.Commerciale`. |
| Tecnico (assistenza) | ✅ | `Ruoli.Tecnico`. |
| **Service Manager** | ❌ | **Mancante**. Ruolo gestionale distinto dai tecnici, deve poter assegnare ticket. |
| Front line | ❌ | Non c'è un ruolo dedicato; chiunque dei "interni" può aprire ticket. |
| Service esterno | ❌ | Non modellato come ruolo / utenza. |
| Amministratore Delegato | ❌ | Solo `Admin` generico (non c'è AD esplicito che possa sbloccare il "nero"). |
| Cliente | ✅ | Vista cliente esiste. |
| Produzione | ✅ | Esiste ma senza permessi specifici (la riunione lo conferma rimandato). |
| Postvendita | ✅ | Idem. |

---

## 12. Riepilogo priorità azioni correttive

### 🔴 Critiche (bloccano un MVP coerente con la riunione)

1. **Implementare escalation solleciti a 5 livelli colore** (giallo bianco / giallo arancio
   / giallo azzurro / rosso / nero) + dashboard Marcella + logica AD-coinvolto al "nero".
2. **Aggiungere API output ore** verso il sistema cartellino esterno (3a API esplicita
   della riunione).
3. **Aggiungere verifica contratto attivo all'apertura ticket** (`TicketService.CreateAsync`).
4. **Chiarire con Leonardo** se Calcestruzzi Pippo v4 (CPP completo con 11×3, allegati A-E,
   ecc.) va mantenuto: oggi è un'implementazione 5x più complessa di quella confermata.
5. **Dashboard solleciti** (Marcella).

### 🟡 Alte

6. **Timer inizio/fine attività** sul ticket (UI + backend).
7. **Vista contratto multi-impianto** (riga per impianto).
8. **Distinzione blocco cliente vs blocco assistenza** (secondo flag su `Cliente`).
9. **Ruolo Service Manager** distinto + policy assegnazione ticket.
10. **Verifica overlay UI conferma manuale cessione**.
11. **Tipologie contratto mancanti**: canoni cartografici, contratto a ore, assistenza
    costruttore aperto, contratto base.

### 🟠 Medie

12. **Causali padre delle tipologie** (Automazioni / Upgrade / Hardware / Software /
    Ricambi / Servizi → tipologie contratto figlie di "Servizi").
13. **Contratto origine** (id stabile cross-rinnovi).
14. **Pagina commessa progetto Genius** (cartella di progetto interna).
15. **Censimento impianti "ideali" non gestiti**.
16. **Ruoli Front line / Service esterno / AD** distinti.

### 🟣 Da validare con cliente (potenziale over-engineering)

17. **CPP allegati A-E + matrice 11×3 + 9 servizi**: tenere o ridurre?
18. **Pagine personali Note + editor Tiptap + Tab in-app**: priorità?
19. **Care Plan opzioni A/B/C** (riunione cita solo Base/Essential/Enterprise).

---

## 13. Note di chiusura

- Quanto richiesto nei PDF iniziali (`Genius-*.pdf`, `Contratto_Calcestruzzi_Pippo_v4.pdf`)
  è in larga parte implementato, ma la riunione del 2026-05-07 **rivede al ribasso**
  alcune complessità (CPP), **introduce gap nuovi** (escalation 5 livelli, output ore,
  ruolo Service Manager) e **rimanda** molti dettagli (pricing, termini contrattuali,
  contratto origine).
- L'implementazione attuale ha **due rischi**:
  1. **Over-engineering** sul CPP (Pippo v4) e sulle Note/Tab (entrambi non confermati).
  2. **Sotto-implementazione** sui solleciti (5 livelli, dashboard Marcella) e
     sull'output ore.
- **Suggerimento operativo**: prossimo round di lavoro = implementare i 5 punti critici e
  contestualmente chiedere a Leonardo conferma su CPP e priorità Note/Tab.

---

*Fine documento. Vedi `00-SPECIFICHE-UNIFICATE.md` per la fonte di verità delle specifiche.*
