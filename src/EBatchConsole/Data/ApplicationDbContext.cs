using EBatchConsole.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Cliente> Clienti => Set<Cliente>();
    public DbSet<Impianto> Impianti => Set<Impianto>();
    public DbSet<Licenza> Licenze => Set<Licenza>();
    public DbSet<Contratto> Contratti => Set<Contratto>();
    public DbSet<VersioneRelease> VersioniRelease => Set<VersioneRelease>();
    public DbSet<BackupRecord> Backup => Set<BackupRecord>();
    public DbSet<Assistenza> Assistenze => Set<Assistenza>();
    public DbSet<Sollecito> Solleciti => Set<Sollecito>();
    public DbSet<FileAllegato> Files => Set<FileAllegato>();
    public DbSet<LogSitoEntry> LogSito => Set<LogSitoEntry>();
    public DbSet<LogEbatchEntry> LogEbatch => Set<LogEbatchEntry>();
    public DbSet<PermessoArea> Permessi => Set<PermessoArea>();

    public DbSet<Ordine> Ordini => Set<Ordine>();
    public DbSet<Progetto> Progetti => Set<Progetto>();
    public DbSet<Anomalia> Anomalie => Set<Anomalia>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<CarePlan> CarePlans => Set<CarePlan>();
    public DbSet<BaselineParametriPesatura> Baselines => Set<BaselineParametriPesatura>();
    public DbSet<KpiSemestrale> KpiSemestrali => Set<KpiSemestrale>();
    public DbSet<StoricoInterventoCpp> StoricoInterventiCpp => Set<StoricoInterventoCpp>();
    public DbSet<ServizioInclusoCpp> ServiziInclusiCpp => Set<ServizioInclusoCpp>();
    public DbSet<ResponsabilitaOpzioneCpp> ResponsabilitaOpzioniCpp => Set<ResponsabilitaOpzioneCpp>();
    public DbSet<ListinoCpp> ListinoCpp => Set<ListinoCpp>();
    public DbSet<ReferenteTecnicoImpianto> ReferentiTecnici => Set<ReferenteTecnicoImpianto>();
    public DbSet<ConfigurazioneHardware> ConfigurazioniHardware => Set<ConfigurazioneHardware>();
    public DbSet<ConfigurazioneAccessoRemoto> ConfigurazioniAccessoRemoto => Set<ConfigurazioneAccessoRemoto>();
    public DbSet<LogAccessoRemoto> LogAccessoRemoto => Set<LogAccessoRemoto>();
    public DbSet<RegistroBackupAutonomo> RegistroBackupAutonomo => Set<RegistroBackupAutonomo>();
    public DbSet<ProtocolloBackupAutonomo> ProtocolliBackupAutonomo => Set<ProtocolloBackupAutonomo>();
    public DbSet<ChecklistAttivazioneStep> ChecklistAttivazione => Set<ChecklistAttivazioneStep>();
    public DbSet<ReportSemestraleCpp> ReportSemestraliCpp => Set<ReportSemestraleCpp>();
    public DbSet<VariabiliSistema> VariabiliSistema => Set<VariabiliSistema>();
    public DbSet<JobRun> JobRuns => Set<JobRun>();
    public DbSet<Pagina> Pagine => Set<Pagina>();
    public DbSet<UserTab> UserTabs => Set<UserTab>();
    public DbSet<TicketSessione> TicketSessioni => Set<TicketSessione>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Cliente>().ToTable("clienti");
        b.Entity<Impianto>().ToTable("impianti")
            .HasOne(x => x.Cliente).WithMany(c => c.Impianti)
            .HasForeignKey(x => x.ClienteId);

        b.Entity<Licenza>().ToTable("licenze")
            .HasOne(x => x.Cliente).WithMany(c => c.Licenze)
            .HasForeignKey(x => x.ClienteId);
        b.Entity<Licenza>().HasIndex(x => x.Ldk).IsUnique();

        b.Entity<Contratto>().ToTable("contratti")
            .HasIndex(x => new { x.ImpiantoId, x.Slug }).IsUnique();
        b.Entity<VersioneRelease>().ToTable("versioni");
        b.Entity<BackupRecord>().ToTable("backup");
        b.Entity<Assistenza>().ToTable("assistenze");
        // (mapping Sollecito esteso più sotto con HasPrecision e HasIndex)
        b.Entity<FileAllegato>().ToTable("files");
        b.Entity<LogSitoEntry>().ToTable("log_sito").HasIndex(x => x.Ts);
        b.Entity<LogEbatchEntry>().ToTable("log_ebatch").HasIndex(x => x.Ts);
        b.Entity<PermessoArea>().ToTable("permessi");

        b.Entity<Ordine>().ToTable("ordini")
            .HasIndex(x => x.NumeroCommessa).IsUnique();
        b.Entity<Progetto>().ToTable("progetti");
        b.Entity<Anomalia>().ToTable("anomalie").HasIndex(x => x.Ts);
        b.Entity<Ticket>().ToTable("tickets")
            .HasIndex(x => x.Numero).IsUnique();

        b.Entity<CarePlan>().ToTable("careplan")
            .HasIndex(x => x.ImpiantoId).IsUnique();
        b.Entity<CarePlan>().HasIndex(x => x.NumeroContratto).IsUnique();
        b.Entity<BaselineParametriPesatura>().ToTable("baseline_pesatura");
        b.Entity<KpiSemestrale>().ToTable("kpi_semestrali")
            .HasIndex(x => new { x.CarePlanId, x.Anno, x.Semestre, x.Codice, x.OpzioneApplicabile });
        b.Entity<StoricoInterventoCpp>().ToTable("storico_interventi_cpp");
        b.Entity<ServizioInclusoCpp>().ToTable("cpp_servizi_inclusi")
            .HasIndex(x => new { x.CarePlanId, x.Codice }).IsUnique();
        b.Entity<ResponsabilitaOpzioneCpp>().ToTable("cpp_responsabilita_opzione")
            .HasIndex(x => new { x.CarePlanId, x.CodiceAttivita }).IsUnique();
        b.Entity<ListinoCpp>().ToTable("cpp_listino")
            .HasIndex(x => new { x.Cluster, x.Livello, x.Versione }).IsUnique();
        b.Entity<ReferenteTecnicoImpianto>().ToTable("cpp_referente_tecnico")
            .HasIndex(x => x.CarePlanId).IsUnique();
        b.Entity<ConfigurazioneHardware>().ToTable("cpp_config_hardware")
            .HasIndex(x => x.CarePlanId).IsUnique();
        b.Entity<ConfigurazioneAccessoRemoto>().ToTable("cpp_config_accesso_remoto")
            .HasIndex(x => x.CarePlanId).IsUnique();
        b.Entity<LogAccessoRemoto>().ToTable("cpp_log_accesso_remoto")
            .HasIndex(x => x.Inizio);
        b.Entity<RegistroBackupAutonomo>().ToTable("cpp_registro_backup_autonomo")
            .HasIndex(x => new { x.CarePlanId, x.DataEsecuzione });
        b.Entity<ProtocolloBackupAutonomo>().ToTable("cpp_protocollo_backup_autonomo")
            .HasIndex(x => x.CarePlanId).IsUnique();
        b.Entity<ChecklistAttivazioneStep>().ToTable("cpp_checklist_attivazione")
            .HasIndex(x => new { x.CarePlanId, x.Ordine }).IsUnique();
        b.Entity<ReportSemestraleCpp>().ToTable("cpp_report_semestrale")
            .HasIndex(x => new { x.CarePlanId, x.Anno, x.Semestre }).IsUnique();

        b.Entity<VariabiliSistema>().ToTable("variabili_sistema");
        b.Entity<JobRun>().ToTable("job_runs")
            .HasIndex(x => new { x.JobNome, x.InizioUtc });

        b.Entity<Pagina>().ToTable("pagine")
            .HasIndex(x => new { x.OwnerId, x.ParentId, x.Ordine });
        b.Entity<Pagina>().HasOne(x => x.Parent)
            .WithMany(p => p.Children)
            .HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Cascade);
        b.Entity<UserTab>().ToTable("user_tabs")
            .HasIndex(x => new { x.OwnerId, x.Ordine });
        b.Entity<TicketSessione>().ToTable("ticket_sessioni")
            .HasIndex(x => new { x.TicketId, x.Inizio });
        b.Entity<TicketSessione>().Property(x => x.Ore).HasPrecision(8, 2);

        // ── precision decimali ──
        b.Entity<Licenza>().Property(x => x.Prezzo).HasPrecision(12, 2);
        b.Entity<Contratto>().Property(x => x.Prezzo).HasPrecision(12, 2);
        b.Entity<Contratto>().Property(x => x.OreAssistenzaTotali);
        b.Entity<Contratto>().Property(x => x.OreAssistenzaResidue);
        b.Entity<Contratto>().Property(x => x.CanoneAnnuo).HasPrecision(12, 2);
        b.Entity<Contratto>().Property(x => x.CanoneCartografico).HasPrecision(12, 2);
        b.Entity<Sollecito>().Property(x => x.ImportoDovuto).HasPrecision(12, 2);
        b.Entity<Sollecito>().Property(x => x.TangenteSblocco).HasPrecision(12, 2);
        b.Entity<Sollecito>().ToTable("solleciti").HasIndex(x => new { x.ClienteId, x.LivelloEscalation });
        b.Entity<CarePlan>().Property(x => x.CanoneAnnuo).HasPrecision(12, 2);
        b.Entity<CarePlan>().Property(x => x.CanoneListinoOpzA).HasPrecision(12, 2);
        b.Entity<CarePlan>().Property(x => x.PrezzoListinoCore).HasPrecision(12, 2);
        b.Entity<CarePlan>().Property(x => x.ScontoPercCore).HasPrecision(5, 2);
        b.Entity<CarePlan>().Property(x => x.PrezzoNettoCore).HasPrecision(12, 2);
        b.Entity<CarePlan>().Property(x => x.ScontoPercCpp).HasPrecision(5, 2);
        b.Entity<CarePlan>().Property(x => x.RiduzioneCanonePercOpzione).HasPrecision(5, 2);
        b.Entity<CarePlan>().Property(x => x.CheckUpAnnualeOrePerPdc).HasPrecision(5, 2);
        b.Entity<ListinoCpp>().Property(x => x.PrezzoListinoPerPdcAnno).HasPrecision(12, 2);
        b.Entity<ListinoCpp>().Property(x => x.CanoneNettoPerPdcAnno).HasPrecision(12, 2);
        b.Entity<ListinoCpp>().Property(x => x.ScontoPerc).HasPrecision(5, 2);
        b.Entity<KpiSemestrale>().Property(x => x.SogliaAlertNumerica).HasPrecision(14, 4);
        b.Entity<Ordine>().Property(x => x.Importo).HasPrecision(12, 2);
        b.Entity<Ticket>().Property(x => x.OreUsate).HasPrecision(8, 2);
        b.Entity<BaselineParametriPesatura>().Property(x => x.TolleranzaKg).HasPrecision(8, 2);
        b.Entity<BaselineParametriPesatura>().Property(x => x.SpillamentoKg).HasPrecision(8, 2);
        b.Entity<BaselineParametriPesatura>().Property(x => x.SetpointRallentamento).HasPrecision(8, 2);
        b.Entity<KpiSemestrale>().Property(x => x.Valore).HasPrecision(14, 4);
        b.Entity<KpiSemestrale>().Property(x => x.Baseline).HasPrecision(14, 4);
        b.Entity<StoricoInterventoCpp>().Property(x => x.OreImpiegate).HasPrecision(6, 2);
    }
}
