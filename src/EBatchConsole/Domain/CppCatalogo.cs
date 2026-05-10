namespace EBatchConsole.Domain;

/// <summary>
/// Catalogo statico delle voci del Care Plan Protection da PDF Calcestruzzi Pippo v4.
/// Usato in fase di attivazione per popolare le tabelle di dettaglio del CarePlan.
/// </summary>
public static class CppCatalogo
{
    /// <summary>Articolo 5 — 9 servizi inclusi, descrizione differenziata per livello.</summary>
    public static IEnumerable<ServizioInclusoCpp> ServiziDiLivello(string livello, int carePlanId)
    {
        var l = livello;
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "aggiornamenti", Etichetta = "Aggiornamenti e-Batch e SW PLC", Incluso = true,
            DescrizionePerLivello = "Patch correttive, compatibilità Win10/11, layer Ethernet/IP" };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "sla", Etichetta = "Supporto teleassistenza — SLA", Incluso = true,
            DescrizionePerLivello = l switch { "Essential" => "8h lun-ven", "Professional" => "4h lun-ven", "Enterprise" => "2h lun-ven", _ => "8h lun-ven" } };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "manut_param", Etichetta = "Manutenzione semestrale parametri pesatura", Incluso = true,
            DescrizionePerLivello = l switch { "Essential" => "Analisi base", "Professional" => "Analisi + azioni correttive", "Enterprise" => "Analisi avanzata", _ => "Analisi base" } };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "manut_db", Etichetta = "Manutenzione semestrale database e SW PLC",
            Incluso = l != "Essential", DescrizionePerLivello = l == "Essential" ? "—" : "Inclusa" };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "checkup", Etichetta = "Check-up annuale con report", Incluso = true,
            DescrizionePerLivello = l switch { "Essential" => "Report sintetico", "Professional" => "Report KPI completo", "Enterprise" => "Report + health-check semestrale", _ => "Report sintetico" } };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "monitoraggio", Etichetta = "Monitoraggio remoto", Incluso = true,
            DescrizionePerLivello = l switch { "Essential" => "Report annuale", "Professional" => "Report semestrale", "Enterprise" => "Proattivo + alert early-warning", _ => "Report annuale" } };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "backup", Etichetta = "Backup (modalità secondo opzione scelta)", Incluso = true,
            DescrizionePerLivello = l == "Essential" ? "Mensile" : "Settimanale" };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "formazione", Etichetta = "Formazione base operatori (attivazione)", Incluso = true,
            DescrizionePerLivello = l == "Enterprise" ? "1 sessione estesa 3h" : "1 sessione 2h" };
        yield return new ServizioInclusoCpp { CarePlanId = carePlanId, Codice = "intervento_loco", Etichetta = "Intervento in loco check-up (se necessario)",
            Incluso = l == "Enterprise", DescrizionePerLivello = l == "Enterprise" ? "1 mezza giornata/anno" : "—" };
    }

    /// <summary>Articolo 6.1 — matrice 11 attività × 3 opzioni.</summary>
    public static IEnumerable<ResponsabilitaOpzioneCpp> ResponsabilitaPerOpzione(int carePlanId, string livello)
    {
        var manutDbA = livello == "Essential" ? "Non inclusa" : "Elettrondata (Pro/Ent)";

        var rows = new (string code, string lbl, string a, string b, string c)[]
        {
            ("aggiornamenti",      "Aggiornamenti e-Batch e SW PLC",        "Elettrondata", "Elettrondata", "Elettrondata"),
            ("sla",                "Supporto teleassistenza (SLA)",         "Elettrondata", "Elettrondata", "Elettrondata"),
            ("manut_param",        "Manutenzione semestrale parametri",     "Elettrondata", "Elettrondata", "Cliente (checklist Elettrondata)"),
            ("manut_db",           "Manutenzione semestrale database",      manutDbA, "Elettrondata (Pro/Ent)", "Non inclusa"),
            ("backup_sched",       "Backup — schedulazione",                "Elettrondata", "Cliente",      "Cliente"),
            ("backup_exec",        "Backup — esecuzione",                   "Elettrondata", "Cliente",      "Cliente"),
            ("backup_integrita",   "Backup — verifica integrità",           "Elettrondata (automatica)", "Cliente (su protocollo)", "Cliente (su protocollo)"),
            ("test_ripristino",    "Test di ripristino",                    "Elettrondata (annuale)", "Non incluso", "Non incluso"),
            ("monitoraggio",       "Monitoraggio remoto attivo",            "Elettrondata", "Report periodico", "Non incluso"),
            ("accesso_config",     "Accesso remoto — configurazione",       "Elettrondata", "Elettrondata", "Cliente"),
            ("accesso_manut",      "Accesso remoto — manutenzione",         "Elettrondata", "Cliente",      "Cliente"),
        };
        foreach (var r in rows)
            yield return new ResponsabilitaOpzioneCpp
            {
                CarePlanId = carePlanId,
                CodiceAttivita = r.code, EtichettaAttivita = r.lbl,
                ResponsabileOpzA = r.a, ResponsabileOpzB = r.b, ResponsabileOpzC = r.c,
            };
    }

    /// <summary>Allegato B — 17 KPI semestrali specifici da contratto Pippo.</summary>
    public static IEnumerable<KpiSemestrale> KpiSemestraliPerCarePlan(int carePlanId, int anno, int semestre, string opzione)
    {
        var pesatura = new (string codice, string nome, string descr, string fonte, string alert)[]
        {
            ("VOLO_VS_BASELINE",  "Volo attuale vs baseline", "Differenza tra volo corrente e volo baseline Allegato A, per ogni materiale", "Log cicli e-Batch", "Variazione > 20% dalla baseline"),
            ("TOLLERANZA_MEDIA",  "Tolleranza media",         "Media delle tolleranze effettive nelle ultime 100 pesate per materiale",     "Archivio pesate e-Batch", "Media > 150% della tolleranza impostata"),
            ("ALLARMI_TOLL",      "Allarmi tolleranza",       "Numero di allarmi di tolleranza nel semestre per materiale",                 "Log allarmi e-Batch", "> 10 allarmi/settimana per materiale"),
            ("SPILLAMENTO_MEDIO", "Spillamento medio",        "Media degli spillamenti effettivi nelle ultime 100 pesate",                  "Archivio pesate e-Batch", "Variazione > 30% dalla baseline"),
        };
        foreach (var (codice, nome, descr, fonte, alert) in pesatura)
            yield return new KpiSemestrale { CarePlanId = carePlanId, Anno = anno, Semestre = semestre,
                Categoria = "Pesatura", Codice = codice, Nome = nome, Descrizione = descr, FonteDati = fonte, AlertSe = alert };

        var sistema = new (string codice, string nome, string descr, string fonte, string alert)[]
        {
            ("DB_DIM",          "Dimensione database",  "Dimensione corrente del DB di produzione (MB)", "Sistema e-Batch",   "Crescita > 500 MB rispetto al semestre precedente"),
            ("DB_FRAG",         "Frammentazione DB",    "Grado di frammentazione del database",          "Sistema e-Batch",   "Frammentazione > 20%"),
            ("QUERY_TIME",      "Tempo risposta query", "Tempo medio risposta query ciclo di produzione (ms)", "Log e-Batch", "> 2.000 ms"),
            ("UPTIME",          "Uptime e-Batch",       "Percentuale di disponibilità del sistema nel semestre", "Log eventi e-Batch", "< 99%"),
            ("RIAVVII",         "Riavvii non pianificati", "Numero di riavvii del sistema e-Batch non pianificati nel semestre", "Log eventi e-Batch", "> 2 riavvii"),
            ("VERSIONE",        "Versione installata",  "Versione e-Batch e SW PLC corrente vs versione disponibile", "Elettrondata interno", "Versione non aggiornata"),
        };
        foreach (var (codice, nome, descr, fonte, alert) in sistema)
            yield return new KpiSemestrale { CarePlanId = carePlanId, Anno = anno, Semestre = semestre,
                Categoria = "Sistema", Codice = codice, Nome = nome, Descrizione = descr, FonteDati = fonte, AlertSe = alert };

        var celle = new (string codice, string nome, string descr, string fonte, string alert)[]
        {
            ("CELLE_LETT",  "Letture celle di carico",  "Analisi dei valori di lettura delle celle nel semestre tramite e-Batch", "Dati e-Batch",        "Deriva progressiva o letture anomale"),
            ("CELLE_COER",  "Coerenza letture",         "Coerenza tra le letture delle celle e il peso teorico atteso",          "Archivio pesate e-Batch", "Discrepanza sistematica > 1% del peso nominale"),
        };
        foreach (var (codice, nome, descr, fonte, alert) in celle)
            yield return new KpiSemestrale { CarePlanId = carePlanId, Anno = anno, Semestre = semestre,
                Categoria = "Celle", Codice = codice, Nome = nome, Descrizione = descr, FonteDati = fonte, AlertSe = alert };

        // KPI Backup — uno per opzione (B.4)
        var backupRows = new (string codice, string nome, string descr,
                              string descA, string descB, string descC)[]
        {
            ("BACKUP_ESEGUITO",  "Backup eseguito",  "Verifica esecuzione corretta del backup nel periodo",
                "Automatica — mensile (Ess) / settimanale (Pro/Ent)", "A cura del Cliente — comunicazione mensile/settimanale", "A cura del Cliente — comunicazione mensile"),
            ("BACKUP_INTEGRITA", "Integrità backup", "Verifica integrità del file di backup (checksum)",
                "Automatica ad ogni backup", "A cura del Cliente su protocollo Allegato C", "A cura del Cliente"),
            ("TEST_RIPRISTINO",  "Test di ripristino", "Verifica che il backup sia utilizzabile per un ripristino completo",
                "Annuale in occasione del check-up", "Non incluso — a cura del Cliente", "Non incluso"),
            ("NOTIFICA_ESITO",   "Notifica esito",   "Comunicazione esito al Cliente",
                "Email entro 24h da ogni backup", "A carico del Cliente verso Elettrondata", "A carico del Cliente verso Elettrondata"),
        };
        foreach (var (codice, nome, descr, dA, dB, dC) in backupRows)
        {
            var dDef = opzione switch { "A" => dA, "B" => dB, _ => dC };
            yield return new KpiSemestrale
            {
                CarePlanId = carePlanId, Anno = anno, Semestre = semestre,
                Categoria = "Backup", Codice = codice, Nome = nome, Descrizione = descr,
                FonteDati = "Sistema e-Batch / Cliente",
                OpzioneApplicabile = opzione, AlertSe = dDef,
            };
        }
    }

    /// <summary>Allegato E.1 — 12 step della checklist di attivazione CPP.</summary>
    public static IEnumerable<ChecklistAttivazioneStep> ChecklistAttivazioneStandard(int carePlanId)
    {
        var steps = new[]
        {
            "Installazione e-Batch Core sul PC host",
            "Configurazione SW PLC Ethernet/IP sul PLC OMRON",
            "Test comunicazione e-Batch ↔ PLC: ciclo completo verificato",
            "Migrazione formule di produzione dal sistema precedente",
            "Rilevazione e registrazione baseline parametri pesatura (Allegato A)",
            "Configurazione canale di accesso remoto e test (Allegato C)",
            "Backup configurato e testato (A: da Elettrondata / B: NAS protocollo / C: protocollo Cliente)",
            "Primo backup completo eseguito e integrità verificata",
            "Sessione formazione base operatori (2 ore)",
            "Consegna documento contatti e procedure supporto CPP",
            "Consegna Allegato D — Protocollo Backup (se Opzione B o C)",
            "Prima manutenzione semestrale pianificata e calendarizzata",
        };
        for (int i = 0; i < steps.Length; i++)
            yield return new ChecklistAttivazioneStep
            {
                CarePlanId = carePlanId,
                Ordine = i + 1,
                Attivita = steps[i],
            };
    }
}
