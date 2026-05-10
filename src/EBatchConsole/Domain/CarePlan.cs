using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EBatchConsole.Domain;

/// <summary>
/// Care Plan Protection (CPP) per impianto — replica completa del contratto
/// "Calcestruzzi Pippo v4 per processo".
///
/// Articoli implementati:
///   • Riepilogo: numero contratto, cluster, n. punti di carico, sistema precedente
///   • Parte I: e-Batch Core (prezzo listino, sconto, prezzo netto, una-tantum)
///   • Articolo 5: livello (Essential/Pro/Ent) + servizi inclusi 9 voci
///   • Articolo 6: opzione (A/B/C) + riduzione canone concordata
///   • Articolo 7: riepilogo economico anno 1 + dal 2° anno
///   • Articolo 8: orario copertura, preavviso aggiornamento
///   • Articolo 11: limite responsabilità = canone annuo
///   • Articolo 12: durata, rinnovo automatico, preavviso disdetta 60gg, preavviso variazione canone 90gg
///   • Articolo 13: foro competente
/// </summary>
public class CarePlan
{
    public int Id { get; set; }

    [MaxLength(8)] public string ImpiantoId { get; set; } = "";
    [ForeignKey(nameof(ImpiantoId))]
    public Impianto? Impianto { get; set; }

    // ── Riepilogo contratto (PDF p.1) ──
    /// <summary>Numero contratto CPP (es. "CPP-2026-0001").</summary>
    [MaxLength(40)] public string NumeroContratto { get; set; } = "";

    public DateOnly? DataStipula { get; set; }

    /// <summary>Cluster: Micro / Small / Medium / Large / Enterprise (cfr. PDF, riferimento "Cluster Micro - 1 pdC").</summary>
    [MaxLength(20)] public string Cluster { get; set; } = "Micro";

    /// <summary>Numero punti di carico (pdC) coperti dal contratto.</summary>
    public int NumPuntiCarico { get; set; } = 1;

    /// <summary>Sistema precedente sostituito dall'attivazione (es. "Betonsystem v4.x").</summary>
    [MaxLength(80)] public string? SistemaPrecedente { get; set; }

    // ── Articolo 5: livello + servizi inclusi ──
    /// <summary>Essential | Professional | Enterprise</summary>
    [MaxLength(20)] public string Livello { get; set; } = "Essential";

    /// <summary>A | B | C — opzione di servizio (autonomia cliente).</summary>
    [MaxLength(2)] public string Opzione { get; set; } = "A";

    /// <summary>SLA teleassistenza in ore (8/4/2 secondo livello, art. 5 + 8.2).</summary>
    public int SlaOre { get; set; }

    /// <summary>Orario copertura SLA (lun-ven 8-18 default; Enterprise anche sab 8-13).</summary>
    [MaxLength(120)] public string OrarioCopertura { get; set; } = "Lun-Ven 8:00-18:00";

    /// <summary>"Mensile" (Essential) | "Settimanale" (Pro/Ent).</summary>
    [MaxLength(20)] public string FrequenzaBackup { get; set; } = "Mensile";

    /// <summary>Preavviso minimo per il deploy aggiornamenti e-Batch / SW PLC (art. 8.1).</summary>
    public int PreavvisoAggiornamentoGiorniLav { get; set; } = 5;

    /// <summary>Durata indicativa check-up annuale in ore di teleassistenza per pdC (art. 8.4).</summary>
    public decimal CheckUpAnnualeOrePerPdc { get; set; } = 2;

    // ── Articolo 6: riduzione canone per opzione ──
    /// <summary>Riduzione % concordata sul canone Opz A (es. -10% in Opz B, -25% in Opz C).</summary>
    public decimal RiduzioneCanonePercOpzione { get; set; }

    // ── Parte I: e-Batch Core (una-tantum) ──
    public decimal PrezzoListinoCore { get; set; }
    public decimal ScontoPercCore { get; set; }
    public decimal PrezzoNettoCore { get; set; }
    [MaxLength(40)] public string ModalitaPagamentoCore { get; set; } = "Alla firma";

    // ── Articolo 7: economico CPP ──
    /// <summary>Canone annuo CPP (Opzione A, prima della riduzione).</summary>
    public decimal CanoneListinoOpzA { get; set; }
    /// <summary>Sconto applicato sul canone CPP (default 10%).</summary>
    public decimal ScontoPercCpp { get; set; } = 10;
    /// <summary>Canone effettivamente concordato dopo sconto + riduzione opzione.</summary>
    public decimal CanoneAnnuo { get; set; }
    [MaxLength(40)] public string ModalitaPagamentoCpp { get; set; } = "Annuale anticipata";

    // ── Date contrattuali (Articolo 12) ──
    public DateOnly Decorrenza { get; set; }
    public DateOnly Scadenza { get; set; }
    public bool RinnovoAutomatico { get; set; } = true;
    public int GiorniPreavvisoDisdetta { get; set; } = 60;
    public int GiorniPreavvisoVariazioneCanone { get; set; } = 90;

    // ── Pianificazione manutenzioni ──
    public DateOnly? ProssimaManutenzioneSemestrale { get; set; }
    public DateOnly? ProssimoCheckUpAnnuale { get; set; }

    // ── Versioni attivate (Allegato A.1 / E.2) ──
    [MaxLength(40)] public string? VersioneEbatchAttivata { get; set; }
    [MaxLength(40)] public string? VersioneSwPlcAttivata { get; set; }
    [MaxLength(80)] public string? SistemaOperativo { get; set; }
    [MaxLength(40)] public string? OsBuild { get; set; }
    public DateOnly? DataUltimoAggiornamentoOs { get; set; }

    // ── Articolo 11: disclaimer ──
    /// <summary>Limite responsabilità — sempre = CanoneAnnuo (art. 11).</summary>
    [NotMapped]
    public decimal LimiteResponsabilita => CanoneAnnuo;

    // ── Articolo 13: foro ──
    [MaxLength(80)] public string ForoCompetente { get; set; } = "Tribunale di Modena";

    [MaxLength(20)] public string Stato { get; set; } = "attivo";

    // ── Allegato E.2: dichiarazione attivazione ──
    public DateOnly? DataAttivazioneEffettiva { get; set; }
    [MaxLength(120)] public string? TecnicoResponsabileAttivazione { get; set; }
    [MaxLength(280)] public string? FormazioneOperatoriPartecipanti { get; set; }
    [MaxLength(280)] public string? OsservazioniPendenze { get; set; }
}

/// <summary>
/// Servizi inclusi per livello CPP — Articolo 5 PDF Calcestruzzi Pippo.
/// Una riga per ogni voce del livello, con descrizione specifica per Essential/Pro/Ent.
/// Esempio: "Aggiornamenti e-Batch e SW PLC" → Essential ✓ / Pro ✓ / Ent ✓.
/// </summary>
public class ServizioInclusoCpp
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    /// <summary>Codice della voce: aggiornamenti, sla, manut_param, manut_db, checkup, monitoraggio, backup, formazione, intervento_loco</summary>
    [MaxLength(30)] public string Codice { get; set; } = "";
    [MaxLength(120)] public string Etichetta { get; set; } = "";
    [MaxLength(280)] public string DescrizionePerLivello { get; set; } = "";
    public bool Incluso { get; set; }
}

/// <summary>
/// Matrice responsabilità per opzione — Articolo 6.1 PDF (11 attività × 3 opzioni).
/// Una riga per ogni attività; le tre colonne dicono chi se ne occupa.
/// </summary>
public class ResponsabilitaOpzioneCpp
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    /// <summary>Codice attività: aggiornamenti, sla, manut_param, manut_db, backup_sched, backup_exec, backup_integrita, test_ripristino, monitoraggio, accesso_config, accesso_manut</summary>
    [MaxLength(30)] public string CodiceAttivita { get; set; } = "";
    [MaxLength(120)] public string EtichettaAttivita { get; set; } = "";

    /// <summary>"Elettrondata" | "Cliente" | "Cliente (su protocollo)" | "Non incluso" | "Elettrondata (Pro/Ent)" | "Cliente (checklist Elettrondata)"</summary>
    [MaxLength(60)] public string ResponsabileOpzA { get; set; } = "";
    [MaxLength(60)] public string ResponsabileOpzB { get; set; } = "";
    [MaxLength(60)] public string ResponsabileOpzC { get; set; } = "";
}

/// <summary>
/// Listino prezzi CPP — riferimento PDF v17 Elettrondata
/// (€2665/pdC/anno base, +15% Pro, +30% Ent, sconto -10%).
/// </summary>
public class ListinoCpp
{
    public int Id { get; set; }

    [MaxLength(20)] public string Cluster { get; set; } = "";   // Micro | Small | Medium | …
    [MaxLength(20)] public string Livello { get; set; } = "";   // Essential | Professional | Enterprise
    public decimal PrezzoListinoPerPdcAnno { get; set; }
    public decimal ScontoPerc { get; set; }
    public decimal CanoneNettoPerPdcAnno { get; set; }
    [MaxLength(20)] public string Versione { get; set; } = "v17";
    public DateOnly ValidoDal { get; set; }
}

/// <summary>
/// Allegato A.3 — Baseline parametri pesatura. Una riga per materiale.
/// </summary>
public class BaselineParametriPesatura
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    [MaxLength(60)] public string Materiale { get; set; } = "";
    public int VoloMs { get; set; }
    public decimal TolleranzaKg { get; set; }
    public decimal SpillamentoKg { get; set; }
    public decimal SetpointRallentamento { get; set; }
    [MaxLength(280)] public string Note { get; set; } = "";

    public DateOnly RilevatoIl { get; set; }
}

/// <summary>
/// Allegato B — KPI semestrale (singola misurazione per categoria/nome/periodo).
/// Le 4 categorie sono Pesatura / Sistema / Celle / Backup.
/// </summary>
public class KpiSemestrale
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public int Anno { get; set; }
    public int Semestre { get; set; }

    /// <summary>Pesatura | Sistema | Celle | Backup</summary>
    [MaxLength(20)] public string Categoria { get; set; } = "";
    [MaxLength(60)] public string Codice { get; set; } = "";
    [MaxLength(60)] public string Nome { get; set; } = "";
    [MaxLength(280)] public string Descrizione { get; set; } = "";
    [MaxLength(120)] public string FonteDati { get; set; } = "";

    /// <summary>Per i KPI Backup: opzione A/B/C alla quale il KPI si applica (null = tutte).</summary>
    [MaxLength(2)] public string? OpzioneApplicabile { get; set; }

    public decimal? Valore { get; set; }
    public decimal? Baseline { get; set; }
    public decimal? SogliaAlertNumerica { get; set; }
    [MaxLength(160)] public string? AlertSe { get; set; }

    /// <summary>"OK" | "Attenzione" | "Anomalia".</summary>
    [MaxLength(20)] public string Esito { get; set; } = "OK";
}

/// <summary>
/// Storico interventi del Care Plan (Allegato A.4 — onboarding, manutenzioni semestrali, check-up).
/// </summary>
public class StoricoInterventoCpp
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public DateOnly Data { get; set; }
    [MaxLength(40)]  public string TipoIntervento { get; set; } = "";
    [MaxLength(120)] public string Tecnico { get; set; } = "";
    [MaxLength(500)] public string Descrizione { get; set; } = "";
    [MaxLength(20)]  public string Esito { get; set; } = "Completato";
    public decimal? OreImpiegate { get; set; }
}

/// <summary>
/// Allegato A.1 — Referente tecnico dell'impianto (separato dal cliente).
/// Una riga per CarePlan (1-1).
/// </summary>
public class ReferenteTecnicoImpianto
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    [MaxLength(120)] public string Nome { get; set; } = "";
    [MaxLength(40)]  public string Telefono { get; set; } = "";
    [MaxLength(160)] public string Email { get; set; } = "";
    [MaxLength(120)] public string Ruolo { get; set; } = "Referente tecnico";
}

/// <summary>
/// Allegato A.2 — Configurazione hardware impianto.
/// </summary>
public class ConfigurazioneHardware
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    // PLC
    [MaxLength(80)]  public string PlcModello { get; set; } = "OMRON CJ2M-CPU15";
    [MaxLength(40)]  public string? PlcFirmware { get; set; }

    // Bilance
    public int BilanceInerti { get; set; } = 1;
    public int BilanceCemento { get; set; } = 1;
    public int BilanceAcqua { get; set; } = 1;
    public bool SondeUmidita { get; set; }

    // Celle di carico
    public int NumCelleCarico { get; set; } = 2;
    public DateOnly? UltimaTaratura { get; set; }

    // PC host e-Batch
    [MaxLength(60)]  public string? PcHostMarcaModello { get; set; }
    [MaxLength(40)]  public string? PcCpu { get; set; }
    [MaxLength(20)]  public string? PcRam { get; set; }
    [MaxLength(40)]  public string? PcHd { get; set; }

    // Connessione di rete
    [MaxLength(40)]  public string? IpPlcLocale { get; set; }
    [MaxLength(40)]  public string? IpPcHostLocale { get; set; }
    [MaxLength(40)]  public string SwitchRouter { get; set; } = "";

    // Accesso remoto (sintetico in scheda; dettaglio in ConfigurazioneAccessoRemoto)
    [MaxLength(20)]  public string AccessoRemotoTipo { get; set; } = "TeamViewer";

    // NAS backup (Opzione B)
    [MaxLength(40)]  public string? NasIp { get; set; }
    [MaxLength(20)]  public string? NasCapacita { get; set; }
}

/// <summary>
/// Allegato C — Configurazione accesso remoto.
/// </summary>
public class ConfigurazioneAccessoRemoto
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    /// <summary>TeamViewer | AnyDesk | VPN aziendale | Altro</summary>
    [MaxLength(40)] public string Strumento { get; set; } = "TeamViewer";
    [MaxLength(120)] public string? IdIndirizzo { get; set; }
    public int? PortaPlcEthernetIp { get; set; }
    [MaxLength(40)] public string? IpPlcLocale { get; set; }
    [MaxLength(40)] public string? IpPcHostLocale { get; set; }
    [MaxLength(40)] public string? IpNasBackup { get; set; }
    [MaxLength(120)] public string CredenzialiCustodite { get; set; } = "Vault Elettrondata";

    public DateOnly? DataConfigIniziale { get; set; }
    [MaxLength(120)] public string? TecnicoVerifica { get; set; }
    public DateTime? DataVerifica { get; set; }

    /// <summary>true se attualmente sospeso → SLA sospesi (C.2 + sospensione).</summary>
    public bool Sospeso { get; set; }
    [MaxLength(280)] public string? MotivoSospensione { get; set; }
    public DateTime? SospensioneDa { get; set; }
    public DateTime? SospensioneA { get; set; }
}

/// <summary>
/// Allegato C.4 — Log delle sessioni di accesso remoto.
/// "Ogni sessione di accesso remoto è registrata nel log degli interventi con data, ora, tecnico e attività svolta."
/// </summary>
public class LogAccessoRemoto
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public DateTime Inizio { get; set; }
    public DateTime? Fine { get; set; }
    [MaxLength(120)] public string Tecnico { get; set; } = "";
    [MaxLength(40)]  public string Strumento { get; set; } = "";
    [MaxLength(280)] public string AttivitaSvolta { get; set; } = "";
    [MaxLength(40)]  public string? IpRemoto { get; set; }
}

/// <summary>
/// Allegato D.3 — Registro backup autonomo (Opzioni B/C).
/// Una riga per ogni esecuzione backup eseguita dal cliente.
/// </summary>
public class RegistroBackupAutonomo
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public DateOnly DataEsecuzione { get; set; }
    public bool Eseguito { get; set; }
    [MaxLength(20)] public string? DimensioneFile { get; set; }
    public bool IntegritaVerificata { get; set; }
    [MaxLength(280)] public string? AnomalieRiscontrate { get; set; }
    public bool ComunicatoAElettrondata { get; set; }
    public DateTime? DataComunicazione { get; set; }

    /// <summary>Nome file standard: eBatch_backup_AAAA-MM-GG.zip (Allegato D.2).</summary>
    [MaxLength(80)] public string? NomeFile { get; set; }

    [MaxLength(120)] public string? Tecnico { get; set; }
}

/// <summary>
/// Allegato D — Configurazione protocollo backup autonomo per CarePlan.
/// </summary>
public class ProtocolloBackupAutonomo
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    /// <summary>Numero copie da conservare (3 per Essential, 8 per Pro/Ent).</summary>
    public int CopieDaConservare { get; set; } = 3;

    [MaxLength(20)] public string FrequenzaMinima { get; set; } = "Mensile";
    [MaxLength(80)] public string OrarioConsigliato { get; set; } = "Fuori orario produzione";
    [MaxLength(40)] public string SupportoDestinazione { get; set; } = "USB";   // USB | NAS
    [MaxLength(80)] public string PosizioneConservazione { get; set; } = "Unità separata da PC host";

    /// <summary>Email destinazione comunicazione esiti backup.</summary>
    [MaxLength(160)] public string EmailComunicazioneEsito { get; set; } = "supporto@elettrondata.it";

    public bool ProtocolloAccettato { get; set; }
    public DateOnly? DataAccettazione { get; set; }
}

/// <summary>
/// Allegato E.1 — Checklist 12 step di attivazione CPP.
/// Una riga per ogni step.
/// </summary>
public class ChecklistAttivazioneStep
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public int Ordine { get; set; }
    [MaxLength(280)] public string Attivita { get; set; } = "";
    public bool Eseguita { get; set; }
    public DateOnly? DataEsecuzione { get; set; }
    [MaxLength(120)] public string? Tecnico { get; set; }
    [MaxLength(280)] public string? Note { get; set; }
}

/// <summary>
/// Allegato B.5 — Report semestrale generato (8 sezioni). Si materializza per anno + semestre.
/// </summary>
public class ReportSemestraleCpp
{
    public int Id { get; set; }
    public int CarePlanId { get; set; }
    [ForeignKey(nameof(CarePlanId))]
    public CarePlan? CarePlan { get; set; }

    public int Anno { get; set; }
    public int Semestre { get; set; }
    public DateOnly DataGenerazione { get; set; }
    [MaxLength(120)] public string ResponsabileReportistica { get; set; } = "";

    /// <summary>"verde" | "giallo" | "rosso" — semaforo art. B.5.1</summary>
    [MaxLength(10)] public string SemaforoStato { get; set; } = "verde";
    [MaxLength(280)] public string? CommentoStato { get; set; }

    [MaxLength(2000)] public string? AttivitaEseguite { get; set; }
    [MaxLength(2000)] public string? Raccomandazioni { get; set; }
    [MaxLength(2000)] public string? PianoProssimoSemestre { get; set; }

    /// <summary>PDF generato del report (bytea).</summary>
    public byte[]? Pdf { get; set; }
}
