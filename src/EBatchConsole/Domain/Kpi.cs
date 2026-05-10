namespace EBatchConsole.Domain;

public record KpiDef(string Id, string Lbl, string Group, string Accent, bool Default);

public static class KpiCatalog
{
    public static readonly KpiDef[] All =
    {
        new("plc",     "Versione PLC",       "Sistema",    "teal",    true),
        new("eb",      "Versione EBATCH",    "Sistema",    "primary", true),
        new("ass",     "Ore assistenza",     "Service",    "accent",  true),
        new("backup",  "Ultimo backup",      "Operations", "violet",  true),
        new("files",   "File & allegati",    "Documenti",  "pink",    true),
        new("api",     "API endpoint",       "Sistema",    "lime",    true),
        new("licenze", "Licenze attive",     "Contratti",  "primary", false),
        new("idImp",   "ID impianto & rete", "Sistema",    "teal",    false),
        new("alarms",  "Allarmi 24h",        "Operations", "accent",  false),
        new("uptime",  "Uptime mensile",     "Operations", "lime",    false),
    };

    public static IEnumerable<string> Defaults =>
        All.Where(k => k.Default).Select(k => k.Id);
}
