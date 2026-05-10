using EBatchConsole.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EBatchConsole.Data;

/// <summary>
/// Riproduce fedelmente i dati mock di <c>old/data.jsx</c>:
///   • CLIENTI, IMPIANTI (1..3 per cliente), LICENZE (mode 0/1/2 per cliente)
///   • CONTRATTI, STORICO_VERSIONI, STORICO_BACKUP, STORICO_ASSISTENZE
///   • STORICO_SOLLECITI, FILES_ALLEGATI
///   • LOG_SITO (80 righe), LOG_EBATCH (120 righe)
///   • UTENTI_SISTEMA + PERMESSI_MATRIX
/// Le formule sono ricopiate esattamente in C# (stesso ordine, stesse modulazioni).
/// </summary>
public class DataSeeder(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    EBatchConsole.Services.ILdkService ldk)
{
    public async Task SeedAsync()
    {
        await SeedRolesAsync();

        if (!db.Clienti.Any())
        {
            SeedClienti();
            SeedImpianti();
            SeedLicenzeContrattiEStorici();
            SeedLogs();
            SeedPermessi();
            SeedOrdiniProgetti();
            SeedAnomalieETicket();
            SeedCarePlan();
            SeedVariabiliSistema();
            await db.SaveChangesAsync();
        }

        await SeedUtentiAsync();
    }

    // ─── Ruoli ─────────────────────────────────────────────────────────────
    private async Task SeedRolesAsync()
    {
        foreach (var r in Ruoli.All)
            if (!await roles.RoleExistsAsync(r))
                await roles.CreateAsync(new IdentityRole(r));
    }

    // ─── Clienti (CLIENTI) ─────────────────────────────────────────────────
    private void SeedClienti()
    {
        var data = new[]
        {
            ("c01","Lamiere Padane S.p.A.","Brescia","02145890174","Ing. Marco Rossi","m.rossi@lamierepadane.it","+39 030 2345678","Carpenteria metallica","2019-03-12"),
            ("c02","Officine Meccaniche Veneto","Treviso","03891245019","Geom. Luca Benetton","benetton@omveneto.it","+39 0422 887766","Lavorazioni meccaniche","2020-09-04"),
            ("c03","Acciaierie Lombarde S.r.l.","Lecco","01298734019","Dott. Giorgio Fumagalli","g.fumagalli@acciaielombarde.com","+39 0341 556677","Siderurgia","2017-06-22"),
            ("c04","Plasticform Emilia","Modena","04567890365","Sig. Andrea Manzini","a.manzini@plasticform.it","+39 059 334411","Stampaggio plastica","2021-02-15"),
            ("c05","CTM Componenti S.p.A.","Torino","07823456012","Ing. Paola Giraudo","p.giraudo@ctmcomp.it","+39 011 778899","Automotive Tier-2","2018-11-08"),
            ("c06","Vetreria San Giobbe","Murano (VE)","02718394027","Sig. Roberto Pavan","pavan@sangiobbe.it","+39 041 5274411","Lavorazione vetro","2022-04-01"),
            ("c07","Tessile Bergamasca","Bergamo","03456789016","Sig.ra Elena Locatelli","locatelli@tessilebg.it","+39 035 223344","Tessile industriale","2016-01-19"),
            ("c08","Chimica del Sebino","Iseo (BS)","01890234017","Dr. Stefano Belotti","s.belotti@chimicasebino.com","+39 030 9876543","Chimica fine","2019-07-30"),
            ("c09","Frigotecnica Adriatica","Pesaro","02349876041","Geom. Davide Marotti","d.marotti@frigoadr.it","+39 0721 445566","Refrigerazione industriale","2020-05-11"),
            ("c10","Pastificio Don Camillo","Parma","04123987034","Sig. Lorenzo Fontana","fontana@doncamillo.it","+39 0521 998877","Food processing","2021-10-20"),
            ("c11","Marmi del Carrarese","Carrara","00876543012","Sig. Massimo Bertolucci","bertolucci@marmicarr.it","+39 0585 112233","Lavorazione marmo","2018-03-28"),
            ("c12","Cementi Apuani S.p.A.","Massa","01567823049","Ing. Federica Conti","f.conti@cementiapuani.it","+39 0585 667788","Cemento e calce","2015-09-14"),
            ("c13","Cartiera Toscana S.r.l.","Lucca","02987654031","Sig. Paolo Brunetti","brunetti@cartoscana.it","+39 0583 445522","Cartaria","2017-12-03"),
            ("c14","Conserve del Sud","Salerno","03456712098","Sig.ra Maria Esposito","esposito@conservesud.it","+39 089 332211","Conserviero","2022-08-17"),
            ("c15","Galvanica Trentina","Trento","02109876045","Ing. Hans Müller","h.mueller@galvtn.it","+39 0461 887766","Trattamenti superficiali","2019-11-25"),
        };
        foreach (var (id, rs, ci, pi, re, em, te, se, cd) in data)
        {
            db.Clienti.Add(new Cliente
            {
                Id = id, Codice = id.ToUpperInvariant(),
                RagSoc = rs, Citta = ci, Piva = pi, Referente = re,
                Email = em, Tel = te, Settore = se,
                ClienteDal = DateOnly.Parse(cd),
                AreaGeografica = AreaPerCitta(ci),
                Provincia = ProvinciaPerCitta(ci),
            });
        }
        db.SaveChanges();
    }

    /// <summary>Mappa città → area geografica (mock: tutti italiani salvo Murano).</summary>
    private static string AreaPerCitta(string c) => "Italiana";

    /// <summary>Mappa città → provincia (mock).</summary>
    private static string ProvinciaPerCitta(string c) => c switch
    {
        var s when s.Contains("Brescia") => "BS",
        var s when s.Contains("Treviso") => "TV",
        var s when s.Contains("Lecco") => "LC",
        var s when s.Contains("Modena") => "MO",
        var s when s.Contains("Torino") => "TO",
        var s when s.Contains("Murano") => "VE",
        var s when s.Contains("Bergamo") => "BG",
        var s when s.Contains("Iseo") => "BS",
        var s when s.Contains("Pesaro") => "PU",
        var s when s.Contains("Parma") => "PR",
        var s when s.Contains("Carrara") => "MS",
        var s when s.Contains("Massa") => "MS",
        var s when s.Contains("Lucca") => "LU",
        var s when s.Contains("Salerno") => "SA",
        var s when s.Contains("Trento") => "TN",
        _ => "",
    };

    // ─── PLC tipi ───────────────────────────────────────────────────────────
    private static readonly string[] PLC_TIPI =
    {
        "Siemens S7-1500","Siemens S7-1200","Siemens S7-300",
        "Allen-Bradley CompactLogix 5380","Allen-Bradley ControlLogix 5580",
        "Beckhoff CX5140","Beckhoff CX2040",
        "Schneider M580","Schneider M340",
        "Omron NX1P2","Mitsubishi FX5U",
    };

    /// <summary>Replica di <c>vSemver(seed)</c> dal mock JS.</summary>
    private static string VSemver(int seed)
    {
        int R(int n)
        {
            // ((sin(seed*9301 + n*49297) * 233280) % 1) shape — mantengo bit-per-bit
            var x = (Math.Sin(seed * 9301.0 + n * 49297.0) * 233280.0) % 1 + 1000;
            return (int)Math.Floor(x) % 100;
        }
        return $"{1 + (R(1) % 4)}.{R(2) % 20}.{R(3) % 30}";
    }

    private static readonly string[] NOMI_LINEE =
    {
        "Linea A","Linea B","Reparto Confezionamento",
        "Linea Principale","Cella Robotica 1","Stazione Test","Forno 2"
    };

    // ─── Impianti (IMPIANTI) ────────────────────────────────────────────────
    private void SeedImpianti()
    {
        var clienti = db.Clienti.OrderBy(c => c.Id).ToList();
        int ix = 0;
        for (int ci = 0; ci < clienti.Count; ci++)
        {
            var c = clienti[ci];
            int n = 1 + (ci % 3);
            for (int i = 0; i < n; i++)
            {
                ix++;
                var id = $"i{ix:D3}";
                var plcVer = VSemver(ix);
                var ebVer = $"2.{(ix % 9) + 4}.{(ix * 7) % 30}";
                var online = (ix * 7) % 9 != 0;

                int month = 1 + (ix % 12);
                int day = 1 + ((ix * 3) % 28);
                int year = 2017 + (ix % 8);
                var installato = new DateOnly(year, month, day);

                int hh = ix % 24;
                int mm = (ix * 7) % 60;
                DateTime ultimoBackup = online
                    ? new DateTime(2026, 4, 20 + (ix % 9), hh, mm, 0, DateTimeKind.Utc)
                    : new DateTime(2026, 3, 10 + (ix % 18), 4, 0, 0, DateTimeKind.Utc);

                db.Impianti.Add(new Impianto
                {
                    Id = id,
                    ClienteId = c.Id,
                    Nome = NOMI_LINEE[(ix + i) % NOMI_LINEE.Length],
                    PlcTipo = PLC_TIPI[(ix + ci) % PLC_TIPI.Length],
                    PlcVer = plcVer,
                    EbatchVer = ebVer,
                    Online = online,
                    HeartbeatSec = online ? (ix % 12) + 1 : null,
                    IpAddress = $"10.{20 + ci}.{10 + i}.{100 + (ix % 50)}",
                    Installato = installato,
                    UltimoBackup = ultimoBackup,
                    BackupOk = (ix % 11) != 0,
                    OreAssistenzaTot = 12 + ((ix * 3) % 180),
                });
            }
        }
        db.SaveChanges();
    }

    // ─── Licenze + Contratti + Storici (rimando a sub-helpers) ─────────────
    private void SeedLicenzeContrattiEStorici()
    {
        var clienti = db.Clienti.OrderBy(c => c.Id).ToList();
        var allImp = db.Impianti.OrderBy(i => i.Id).ToList();
        int lx = 0;

        foreach (var c in clienti)
        {
            var impCl = allImp.Where(i => i.ClienteId == c.Id).ToList();
            if (impCl.Count == 0) continue;
            int seed = c.Id[2] + c.Id[1];
            int mode = seed % 3;

            if (mode == 0)
            {
                lx++;
                db.Licenze.Add(new Licenza
                {
                    Id = $"L{lx:D3}",
                    Ldk = ldk.Genera(c.Id, impCl.First().Id),
                    ClienteId = c.Id,
                    Tipo = "Site License",
                    Copertura = "Tutti gli impianti",
                    Impianti = impCl.Select(i => i.Id).ToArray(),
                    Moduli = new[] { "EBATCH Core", "API v3", "Backup Cloud", "Multi-PLC" },
                    Seats = 8 + (seed % 6),
                    Prezzo = 7800 + (seed * 90) % 4200,
                    Pagato = seed % 4 != 0,
                    DataAttivazione = new DateOnly(2024, 6, 1),
                    DataScadenza = new DateOnly(2026, 6 + (seed % 6), 30),
                    Stato = seed % 7 == 0 ? "in scadenza" : "attiva",
                    ImpiantoSnapshotId = impCl.First().Id,
                    ClienteSnapshotId = c.Id,
                });
            }
            else if (mode == 1)
            {
                for (int k = 0; k < impCl.Count; k++)
                {
                    lx++;
                    var imp = impCl[k];
                    db.Licenze.Add(new Licenza
                    {
                        Id = $"L{lx:D3}",
                        Ldk = ldk.Genera(c.Id, imp.Id),
                        ClienteId = c.Id,
                        Tipo = "Per-Plant License",
                        Copertura = imp.Nome,
                        Impianti = new[] { imp.Id },
                        Moduli = new[] { "EBATCH Core", "API v3" },
                        Seats = 3,
                        Prezzo = 3200 + (k * 250),
                        Pagato = (seed + k) % 3 != 0,
                        DataAttivazione = new DateOnly(2024, 9, 15),
                        DataScadenza = new DateOnly(2026, 3 + ((seed + k) % 9), 20),
                        Stato = (seed + k) % 6 == 0 ? "in scadenza" : "attiva",
                        ImpiantoSnapshotId = imp.Id, ClienteSnapshotId = c.Id,
                    });
                }
            }
            else
            {
                if (impCl.Count >= 2)
                {
                    lx++;
                    var firstN = impCl.Take(impCl.Count - 1).ToList();
                    db.Licenze.Add(new Licenza
                    {
                        Id = $"L{lx:D3}", Ldk = ldk.Genera(c.Id, firstN.First().Id), ClienteId = c.Id,
                        Tipo = "Multi-Plant License",
                        Copertura = string.Join(" + ", firstN.Select(i => i.Nome)),
                        Impianti = firstN.Select(i => i.Id).ToArray(),
                        Moduli = new[] { "EBATCH Core", "API v3", "Backup Cloud" },
                        Seats = 5, Prezzo = 5600, Pagato = true,
                        DataAttivazione = new DateOnly(2025, 1, 10),
                        DataScadenza = new DateOnly(2026, 12, 31),
                        Stato = "attiva",
                        ImpiantoSnapshotId = firstN.First().Id, ClienteSnapshotId = c.Id,
                    });
                    lx++;
                    var last = impCl[^1];
                    db.Licenze.Add(new Licenza
                    {
                        Id = $"L{lx:D3}", Ldk = ldk.Genera(c.Id, last.Id), ClienteId = c.Id,
                        Tipo = "Per-Plant License",
                        Copertura = last.Nome,
                        Impianti = new[] { last.Id },
                        Moduli = new[] { "EBATCH Core" },
                        Seats = 2, Prezzo = 2800, Pagato = false,
                        DataAttivazione = new DateOnly(2025, 8, 1),
                        DataScadenza = new DateOnly(2026, 5, 15),
                        Stato = "in scadenza",
                        ImpiantoSnapshotId = last.Id, ClienteSnapshotId = c.Id,
                    });
                }
                else
                {
                    lx++;
                    db.Licenze.Add(new Licenza
                    {
                        Id = $"L{lx:D3}", Ldk = ldk.Genera(c.Id, impCl[0].Id), ClienteId = c.Id,
                        Tipo = "Per-Plant License",
                        Copertura = impCl[0].Nome,
                        Impianti = new[] { impCl[0].Id },
                        Moduli = new[] { "EBATCH Core", "API v3" },
                        Seats = 3, Prezzo = 3400, Pagato = true,
                        DataAttivazione = new DateOnly(2025, 2, 10),
                        DataScadenza = new DateOnly(2026, 8, 30),
                        Stato = "attiva",
                        ImpiantoSnapshotId = impCl[0].Id, ClienteSnapshotId = c.Id,
                    });
                }
            }
        }

        db.SaveChanges();

        // Allinea statoPagamento alle Pagato bool
        foreach (var l in db.Licenze.ToList())
            l.StatoPagamento = l.Pagato ? "pagato" : "non pagato";
        db.SaveChanges();

        // Propaga LDK al primo impianto coperto (per impianti EBATCH).
        foreach (var l in db.Licenze.AsNoTracking().ToList())
        {
            var primo = l.Impianti.FirstOrDefault();
            if (primo is null) continue;
            var imp = db.Impianti.Find(primo);
            if (imp is null || !string.IsNullOrEmpty(imp.Ldk)) continue;
            imp.Ldk = l.Ldk;
            imp.RicettaJson = """{"version":1,"materiali":["inerti","cemento","acqua"],"silos":3}""";
        }
        db.SaveChanges();

        // Per ogni impianto: contratti + versioni + backup + assistenze + solleciti + files
        foreach (var imp in allImp)
        {
            SeedContrattiPerImpianto(imp);
            SeedVersioniPerImpianto(imp, "plc");
            SeedVersioniPerImpianto(imp, "eb");
            SeedBackupPerImpianto(imp);
            SeedAssistenzePerImpianto(imp);
            SeedFilesPerImpianto(imp);
        }
        db.SaveChanges();

        foreach (var imp in allImp)
            foreach (var contr in db.Contratti.Where(c => c.ImpiantoId == imp.Id).ToList())
                SeedSollecitiPerContratto(imp, contr);
        db.SaveChanges();
    }

    private void SeedContrattiPerImpianto(Impianto imp)
    {
        int seed = imp.Id[2] + imp.Id[3];
        var rows = new (string slug, string tipo, string stato, bool pagato, decimal prezzo, string att, string sca, int sol)[]
        {
            ("lic","Licenza",       seed % 5 == 0 ? "scaduto" : "attivo", seed % 4 != 0, 4800 + (seed * 100) % 3200, "2024-01-15","2026-12-31", seed % 4 == 0 ? 2 : 0),
            ("man","Manutenzione",  "attivo",                              seed % 3 != 0, 2400 + (seed * 80)  % 1500, "2025-03-01","2026-08-15", seed % 3 == 0 ? 1 : 0),
            ("ass","Assistenza",    seed % 6 == 0 ? "in scadenza" : "attivo", seed % 5 != 1, 1800 + (seed * 60) % 1200, "2025-09-10","2026-09-09", seed % 7 == 0 ? 3 : 0),
        };
        foreach (var r in rows)
        {
            var canonico = r.slug switch
            {
                "lic" => "licenza",
                "man" => "manutenzione",
                "ass" => "assistenza",
                _ => "licenza",
            };
            int? oreTot = canonico == "assistenza" ? 40 + (seed % 80) : null;
            int? oreRes = canonico == "assistenza" ? Math.Max(0, oreTot!.Value - (seed * 3 % 30)) : null;
            db.Contratti.Add(new Contratto
            {
                ImpiantoId = imp.Id, Slug = r.slug, Tipo = r.tipo,
                TipoCanonico = canonico,
                Stato = r.stato, Pagato = r.pagato, Prezzo = r.prezzo,
                DataAttivazione = DateOnly.Parse(r.att),
                DataScadenza = DateOnly.Parse(r.sca),
                Solleciti = r.sol,
                OreAssistenzaTotali = oreTot,
                OreAssistenzaResidue = oreRes,
                RinnovoAutomatico = canonico == "assistenza" || canonico == "manutenzione",
                GiorniPreavvisoDisdetta = canonico == "assistenza" ? 60 : 0,
            });
        }
    }

    private void SeedVersioniPerImpianto(Impianto imp, string kind)
    {
        var b = kind == "plc" ? "3" : "2";
        int releases = 5 + (imp.Id[2] % 3);
        var noteList = new[] { "Hotfix sicurezza","Major release","Ottimizzazione IO","Patch ricetta","Aggiornamento driver","Nuova UI HMI" };
        var list = new List<VersioneRelease>();
        for (int i = 0; i < releases; i++)
        {
            int year = 2021 + (i % 5);
            int month = 1 + ((i * 2) % 12);
            int day = 5 + ((i * 5) % 25);
            list.Add(new VersioneRelease
            {
                ImpiantoId = imp.Id,
                Kind = kind,
                Versione = $"{b}.{i}.{(i * 7 + 3) % 30}",
                Data = new DateOnly(year, month, day),
                Note = noteList[i % noteList.Length],
            });
        }
        list.Reverse();
        db.VersioniRelease.AddRange(list);
    }

    private void SeedBackupPerImpianto(Impianto imp)
    {
        for (int i = 0; i < 14; i++)
        {
            bool ok = (imp.Id[2] + i) % 7 != 0;
            // mock: aprile (mese 3 in JS Date) → in C# = 4
            int day = 28 - i;
            DateTime d = day >= 1
                ? new DateTime(2026, 4, day, 3, 0, 0, DateTimeKind.Utc)
                : new DateTime(2026, 3, 31 + day, 3, 0, 0, DateTimeKind.Utc);
            db.Backup.Add(new BackupRecord
            {
                ImpiantoId = imp.Id,
                Data = d,
                Esito = ok ? "ok" : "errore",
                Dimensione = $"{(0.8 + (i * 0.13) % 2.4):F2} GB",
                Durata = $"{4 + (i * 3) % 11}m {(i * 7) % 60}s",
            });
        }
    }

    private void SeedAssistenzePerImpianto(Impianto imp)
    {
        var titoli = new[]
        {
            "Errore comunicazione PLC","Aggiornamento firmware EBATCH",
            "Taratura ricetta linea","Sostituzione modulo IO analogico",
            "Configurazione nuova ricetta","Anomalia su sensore di livello",
            "Backup di emergenza post-blackout","Formazione operatori",
        };
        var tecn = new[] { "M. Bianchi", "A. Ferrari", "L. De Santis", "S. Marini" };
        var tipi = new[] { "Remoto", "On-site", "Remoto", "Telefono" };
        for (int i = 0; i < 9; i++)
        {
            int month = 1 + (i % 4);
            int day = 3 + (i * 3) % 25;
            db.Assistenze.Add(new Assistenza
            {
                ImpiantoId = imp.Id,
                Data = new DateOnly(2026, month, day),
                Tecnico = tecn[i % tecn.Length],
                Titolo = titoli[(i + imp.Id[2]) % titoli.Length],
                Ore = 1 + (i * 2 + 1) % 9,
                Tipo = tipi[i % tipi.Length],
            });
        }
    }

    private void SeedSollecitiPerContratto(Impianto imp, Contratto contr)
    {
        int n = (imp.Id[2] + contr.Slug[0]) % 4;
        for (int i = 0; i < n; i++)
        {
            int month = 1 + (i % 4);
            int day = 5 + i * 6;
            db.Solleciti.Add(new Sollecito
            {
                ImpiantoId = imp.Id,
                ContrattoSlug = contr.Slug,
                Data = new DateOnly(2026, month, day),
                Oggetto = "Sollecito di pagamento contratto",
                Mittente = "amministrazione@elettrondata.it",
                Stato = i == n - 1 ? "inviato" : "aperto",
            });
        }
    }

    private void SeedFilesPerImpianto(Impianto imp)
    {
        var defaults = new (string nome, string tipo, string size, string data)[]
        {
            ("Schema_elettrico_Q1.pdf",  "pdf","2.4 MB","2026-04-12"),
            ("Manuale_PLC_S7-1500.pdf",  "pdf","8.1 MB","2025-11-03"),
            ("Ricetta_Linea_A.csv",      "csv","34 KB", "2026-04-22"),
            ("Verbale_collaudo.pdf",     "pdf","1.2 MB","2025-09-18"),
            ("Foto_quadro_DCS.jpg",      "img","3.7 MB","2026-02-14"),
            ("Backup_config_2026Q1.zip", "zip","120 MB","2026-03-31"),
        };
        int take = 3 + (imp.Id[2] % 4);
        foreach (var f in defaults.Take(take))
        {
            db.Files.Add(new FileAllegato
            {
                ImpiantoId = imp.Id,
                Nome = f.nome,
                Tipo = f.tipo,
                Size = f.size,
                Data = DateOnly.Parse(f.data),
            });
        }
    }

    // ─── Logs ───────────────────────────────────────────────────────────────
    private void SeedLogs()
    {
        var azioni = new (string code, string label, string lvl)[]
        {
            ("LOGIN",      "Login utente", "info"),
            ("LOGOUT",     "Logout utente", "info"),
            ("UPDATE",     "Aggiornata anagrafica cliente", "info"),
            ("CREATE",     "Creato nuovo impianto", "info"),
            ("DELETE",     "Eliminato file allegato", "warn"),
            ("MAIL_SEND",  "Inviato sollecito di pagamento", "info"),
            ("CONTRACT",   "Modificato contratto", "info"),
            ("BACKUP_REQ", "Richiesto backup manuale", "info"),
            ("LOGIN_FAIL", "Tentativo di login fallito", "error"),
            ("PERM_CHANGE","Modificati permessi utente", "warn"),
            ("API_CALL",   "Chiamata API esterna", "info"),
        };
        var utenti = new[] { "m.bianchi","a.ferrari","l.desantis","s.marini","c.rinaldi","sistema" };
        for (int i = 0; i < 80; i++)
        {
            var a = azioni[(i * 3) % azioni.Length];
            int hh = 23 - (i % 24);
            int mm = (i * 7) % 60;
            int ss = (i * 11) % 60;
            int day = Math.Max(29 - i / 12, 1);
            db.LogSito.Add(new LogSitoEntry
            {
                Ts = new DateTime(2026, 4, day, hh, mm, ss, DateTimeKind.Utc),
                Livello = a.lvl, Azione = a.code,
                Utente = utenti[i % utenti.Length],
                Dettaglio = a.label,
                Ip = $"10.0.{(i * 3) % 255}.{(i * 7) % 255}",
            });
        }

        var eventi = new (string code, string label, string lvl)[]
        {
            ("HEARTBEAT_OK","Heartbeat ricevuto","info"),
            ("PLC_READ","Lettura tag PLC","info"),
            ("PLC_WRITE","Scrittura tag PLC","info"),
            ("BATCH_START","Avviato batch produttivo","info"),
            ("BATCH_END","Concluso batch produttivo","info"),
            ("ALARM","Allarme da impianto","warn"),
            ("COMM_LOST","Persa comunicazione PLC","error"),
            ("COMM_OK","Ripristinata comunicazione PLC","info"),
            ("RECIPE_LOAD","Caricata ricetta","info"),
            ("BACKUP_DONE","Backup completato","info"),
            ("BACKUP_FAIL","Backup fallito","error"),
            ("CONFIG_PUSH","Aggiornata configurazione remota","info"),
        };
        var firstImp = db.Impianti.OrderBy(i => i.Id).Take(8).Select(i => i.Id).ToArray();
        var tags = new[] { "T101_TEMP","P_LINEA_2","V_OUTLET","COND_AIR","LV_SILO" };
        for (int i = 0; i < 120; i++)
        {
            var e = eventi[(i * 5) % eventi.Length];
            int hh = 23 - (i % 24);
            int mm = (i * 13) % 60;
            int ss = (i * 17) % 60;
            int day = Math.Max(29 - i / 18, 1);
            db.LogEbatch.Add(new LogEbatchEntry
            {
                Ts = new DateTime(2026, 4, day, hh, mm, ss, DateTimeKind.Utc),
                Millis = (i * 23) % 1000,
                Livello = e.lvl, Codice = e.code,
                ImpiantoId = firstImp[i % firstImp.Length],
                Tag = tags[i % tags.Length],
                Valore = ((i * 13.7) % 200).ToString("F2"),
                Messaggio = e.label,
            });
        }
    }

    // ─── Permessi ───────────────────────────────────────────────────────────
    private void SeedPermessi()
    {
        var rows = new (string area, string ad, string te, string am, string co, string vi, string cl)[]
        {
            ("Dashboard admin",    "RW","RW","R","R","R","—"),
            ("Vista Cliente",      "RW","R","R","R","—","R"),
            ("Clienti & Impianti", "RW","RW","R","RW","R","—"),
            ("Contratti",          "RW","R","RW","RW","—","R"),
            ("Licenze",            "RW","R","RW","RW","R","R"),
            ("Solleciti & Email",  "RW","—","RW","RW","—","—"),
            ("File & Allegati",    "RW","RW","R","R","R","R"),
            ("Backup",             "RW","RW","—","—","R","—"),
            ("API EBATCH",         "RW","RW","—","—","—","—"),
            ("Log sistema",        "RW","R","R","—","—","—"),
            ("Gestione utenti",    "RW","—","—","—","—","—"),
        };
        foreach (var r in rows)
        {
            db.Permessi.Add(new PermessoArea
            {
                Area = r.area,
                Admin = r.ad, Tecnico = r.te, Amministrazione = r.am,
                Commerciale = r.co, Viewer = r.vi, Cliente = r.cl,
            });
        }
    }

    // ─── Ordini / Commesse + Progetti ──────────────────────────────────────
    private void SeedOrdiniProgetti()
    {
        var clienti = db.Clienti.AsNoTracking().OrderBy(c => c.Id).ToList();
        var rng = new Random(42);
        int i = 0;
        foreach (var c in clienti)
        {
            int n = 1 + rng.Next(3);
            for (int k = 0; k < n; k++)
            {
                i++;
                db.Ordini.Add(new Ordine
                {
                    NumeroCommessa = $"CM-2026-{i:D4}",
                    ClienteId = c.Id,
                    Descrizione = $"Fornitura e attivazione e-Batch Core - {c.RagSoc}",
                    Data = new DateOnly(2025, 1 + (i % 12), 1 + (i % 27)),
                    Importo = 4000 + rng.Next(8000),
                    MetodoPagamento = (i % 3) switch { 0 => "Bonifico SEPA", 1 => "RID/SDD", _ => "Bonifico anticipato" },
                    Note = i % 4 == 0 ? "Acconto 30% alla firma" : "",
                    Stato = (i % 5) switch { 0 => "aperto", 1 => "confermato", 2 => "evaso", _ => "evaso" },
                    RifNav = $"NAV-{i:D5}",
                    RifTse = $"TSE-{i:D5}",
                });
            }

            // 1 progetto per cliente
            db.Progetti.Add(new Progetto
            {
                ClienteId = c.Id,
                Descrizione = $"Revamping impianto {c.RagSoc}",
                Settore = c.Settore,
                DataInizio = new DateOnly(2025, 6 + (i % 6), 1),
                DataFine = (i % 3 == 0) ? null : new DateOnly(2026, 12, 31),
                Stato = (i % 3) switch { 0 => "attivo", 1 => "completato", _ => "attivo" },
            });
        }
    }

    // ─── Anomalie + Ticket ──────────────────────────────────────────────────
    private void SeedAnomalieETicket()
    {
        var imps = db.Impianti.AsNoTracking().OrderBy(i => i.Id).ToList();
        var codes = new[] { "PLC_TIMEOUT", "RECIPE_DRIFT", "TOLERANCE_HIGH", "DB_QUERY_SLOW", "BACKUP_FAIL", "COMM_LOST" };
        var lvls = new[] { "warn", "warn", "error", "warn", "error", "critical" };
        var origini = new[] { "ebatch", "impianto", "ebatch", "ebatch", "ebatch", "impianto" };

        for (int n = 0; n < 60; n++)
        {
            var imp = imps[n % imps.Count];
            var ci = n % codes.Length;
            db.Anomalie.Add(new Anomalia
            {
                ImpiantoId = imp.Id,
                Ts = new DateTime(2026, 4, Math.Max(29 - n / 5, 1), 9 + (n % 8), (n * 7) % 60, 0, DateTimeKind.Utc),
                Codice = codes[ci],
                Livello = lvls[ci],
                Origine = origini[ci],
                Descrizione = $"Anomalia {codes[ci]} su impianto {imp.Nome}",
                Risolta = n % 3 == 0,
                RisoltaIl = n % 3 == 0 ? new DateTime(2026, 4, Math.Max(29 - n / 5, 1), 18, 0, 0, DateTimeKind.Utc) : null,
                RisoltaDa = n % 3 == 0 ? "a.ferrari" : null,
            });
        }

        // Ticket Teleassist
        var titoli = new[]
        {
            "Errore ciclo dosaggio", "Aggiornamento ricetta cliente", "Configurazione nuova bilancia",
            "Backup non eseguito", "Driver PLC da aggiornare", "Anomalia heartbeat", "Formazione operatori"
        };
        var tecnici = new[] { "a.ferrari", "l.desantis", "s.marini", null };
        var stati = new[] { "da_completare", "in_corso", "in_corso", "completato", "da_completare" };

        for (int t = 0; t < 24; t++)
        {
            var imp = imps[t % imps.Count];
            var stato = stati[t % stati.Length];
            db.Tickets.Add(new Ticket
            {
                Numero = $"T-2026-{t + 100:D5}",
                ImpiantoId = imp.Id,
                ClienteId = imp.ClienteId,
                Titolo = titoli[t % titoli.Length],
                Descrizione = $"Richiesta di assistenza n. {t + 100} su impianto {imp.Nome}",
                Stato = stato,
                Priorita = 1 + (t % 4),
                AssegnatoA = tecnici[t % tecnici.Length],
                ApertoDa = "frontline",
                Ts = new DateTime(2026, 4, Math.Max(29 - t, 1), 10, (t * 11) % 60, 0, DateTimeKind.Utc),
                PresoInCarico = stato == "in_corso" || stato == "completato"
                    ? new DateTime(2026, 4, Math.Max(29 - t, 1), 11, 0, 0, DateTimeKind.Utc) : null,
                Completato = stato == "completato"
                    ? new DateTime(2026, 4, Math.Max(29 - t, 1), 16, 30, 0, DateTimeKind.Utc) : null,
                OrePreviste = 1 + (t % 6),
                OreUsate = stato == "completato" ? (decimal?)(1 + (t % 6) + 0.5m) : (stato == "in_corso" ? 0.5m : null),
            });
        }
    }

    // ─── Care Plan + Baseline + KPI semestrali + Storico interventi ────────
    private void SeedCarePlan()
    {
        // 1) Listino prezzi v17 (cluster Micro × 3 livelli × sconto 10%)
        if (!db.ListinoCpp.Any())
        {
            decimal listinoBase = 2665m;
            var moltLiv = new[] { ("Essential", 1.00m), ("Professional", 1.15m), ("Enterprise", 1.30m) };
            foreach (var cluster in new[] { "Micro", "Small", "Medium", "Large" })
            {
                decimal moltCluster = cluster switch { "Small" => 1.4m, "Medium" => 1.8m, "Large" => 2.5m, _ => 1.0m };
                foreach (var (liv, mol) in moltLiv)
                {
                    var listino = decimal.Round(listinoBase * mol * moltCluster, 2);
                    var sconto = 10m;
                    db.ListinoCpp.Add(new ListinoCpp
                    {
                        Cluster = cluster, Livello = liv,
                        PrezzoListinoPerPdcAnno = listino,
                        ScontoPerc = sconto,
                        CanoneNettoPerPdcAnno = decimal.Round(listino * (1 - sconto / 100m), 2),
                        Versione = "v17",
                        ValidoDal = new DateOnly(2026, 1, 1),
                    });
                }
            }
            db.SaveChanges();
        }

        // 2) CarePlan per i primi 10 impianti, popolando tutte le sub-tabelle Allegati A/C/D/E
        var imps = db.Impianti.AsNoTracking().OrderBy(i => i.Id).Take(10).ToList();
        var livelli = new[] { "Essential", "Professional", "Enterprise" };
        var opzioni = new[] { "A", "B", "C" };
        int seed = 0;

        foreach (var imp in imps)
        {
            seed++;
            var liv = livelli[seed % livelli.Length];
            var opz = opzioni[seed % opzioni.Length];
            var sla = liv switch { "Essential" => 8, "Professional" => 4, "Enterprise" => 2, _ => 8 };
            var freq = liv == "Essential" ? "Mensile" : "Settimanale";

            // Calcolo canone: listino × livello × sconto 10% × riduzione opzione
            var moltLiv = liv switch { "Professional" => 1.15m, "Enterprise" => 1.30m, _ => 1.0m };
            var canoneListino = decimal.Round(2665m * moltLiv, 2);
            var riduzioneOpz = opz switch { "B" => 12m, "C" => 25m, _ => 0m };
            var canoneNetto = decimal.Round(canoneListino * 0.9m * (1 - riduzioneOpz / 100m), 2);

            var cpp = new CarePlan
            {
                NumeroContratto = $"CPP-2026-{seed:D4}",
                DataStipula = new DateOnly(2025, 12, 15),
                Cluster = "Micro", NumPuntiCarico = 1,
                SistemaPrecedente = "Betonsystem v4.x",
                ImpiantoId = imp.Id,
                Livello = liv,
                Opzione = opz,
                SlaOre = sla,
                OrarioCopertura = liv == "Enterprise"
                    ? "Lun-Ven 8:00-18:00 + Sab 8:00-13:00"
                    : "Lun-Ven 8:00-18:00",
                FrequenzaBackup = freq,
                PreavvisoAggiornamentoGiorniLav = 5,
                CheckUpAnnualeOrePerPdc = 2m,
                RiduzioneCanonePercOpzione = riduzioneOpz,
                PrezzoListinoCore = 5070m,
                ScontoPercCore = 15m,
                PrezzoNettoCore = decimal.Round(5070m * 0.85m, 2),
                ModalitaPagamentoCore = "Alla firma",
                CanoneListinoOpzA = canoneListino,
                ScontoPercCpp = 10m,
                CanoneAnnuo = canoneNetto,
                ModalitaPagamentoCpp = "Annuale anticipata",
                Decorrenza = new DateOnly(2026, 1, 1),
                Scadenza = new DateOnly(2026, 12, 31),
                RinnovoAutomatico = true,
                GiorniPreavvisoDisdetta = 60,
                GiorniPreavvisoVariazioneCanone = 90,
                ProssimaManutenzioneSemestrale = new DateOnly(2026, 7, 15),
                ProssimoCheckUpAnnuale = new DateOnly(2026, 12, 20),
                VersioneEbatchAttivata = "e-Batch Core 3.1.0",
                VersioneSwPlcAttivata = "SW PLC Ethernet/IP Elettrondata v2.4",
                SistemaOperativo = "Windows 10 Pro 64-bit",
                OsBuild = "19045",
                ForoCompetente = "Tribunale di Modena",
                Stato = "attivo",
                DataAttivazioneEffettiva = new DateOnly(2026, 1, 5),
                TecnicoResponsabileAttivazione = "Agostino Pio Calasanzio",
                FormazioneOperatoriPartecipanti = "Mario Rossi, Luigi Verdi (turno A)",
            };
            db.CarePlans.Add(cpp);
            db.SaveChanges();

            // Allegato A.3 — Baseline parametri pesatura
            db.Baselines.AddRange(new[]
            {
                new BaselineParametriPesatura { CarePlanId = cpp.Id, Materiale = "Inerte 1 (sabbia)", VoloMs = 350, TolleranzaKg = 12.5m, SpillamentoKg = 5.0m, SetpointRallentamento = 90.0m, RilevatoIl = cpp.Decorrenza },
                new BaselineParametriPesatura { CarePlanId = cpp.Id, Materiale = "Inerte 2 (ghiaia)", VoloMs = 400, TolleranzaKg = 15.0m, SpillamentoKg = 6.0m, SetpointRallentamento = 92.0m, RilevatoIl = cpp.Decorrenza },
                new BaselineParametriPesatura { CarePlanId = cpp.Id, Materiale = "Cemento",           VoloMs = 280, TolleranzaKg =  4.0m, SpillamentoKg = 1.5m, SetpointRallentamento = 95.0m, RilevatoIl = cpp.Decorrenza },
                new BaselineParametriPesatura { CarePlanId = cpp.Id, Materiale = "Acqua",             VoloMs = 220, TolleranzaKg =  2.0m, SpillamentoKg = 0.5m, SetpointRallentamento = 88.0m, RilevatoIl = cpp.Decorrenza },
                new BaselineParametriPesatura { CarePlanId = cpp.Id, Materiale = "Additivo 1",        VoloMs = 180, TolleranzaKg =  1.0m, SpillamentoKg = 0.2m, SetpointRallentamento = 92.0m, RilevatoIl = cpp.Decorrenza, Note = "(se presente)" },
            });

            // Allegato A.4 — storico onboarding
            db.StoricoInterventiCpp.Add(new StoricoInterventoCpp
            {
                CarePlanId = cpp.Id, Data = cpp.Decorrenza, TipoIntervento = "attivazione",
                Tecnico = "Agostino Pio Calasanzio",
                Descrizione = "Onboarding iniziale: installazione e-Batch Core, configurazione accesso remoto, primo backup, baseline parametri pesatura, sessione formazione operatori.",
                Esito = "Completato", OreImpiegate = 4,
            });

            // Allegato A.1 — Referente tecnico (placeholder)
            db.ReferentiTecnici.Add(new ReferenteTecnicoImpianto
            {
                CarePlanId = cpp.Id,
                Nome = "Da compilare",
                Telefono = "",
                Email = "",
                Ruolo = "Referente tecnico impianto",
            });

            // Allegato A.2 — Configurazione hardware
            db.ConfigurazioniHardware.Add(new ConfigurazioneHardware
            {
                CarePlanId = cpp.Id,
                PlcModello = "OMRON CJ2M-CPU15",
                PlcFirmware = "v1.4",
                BilanceInerti = 1, BilanceCemento = 1, BilanceAcqua = 1,
                SondeUmidita = false,
                NumCelleCarico = 2,
                UltimaTaratura = new DateOnly(2025, 11, 15),
                PcHostMarcaModello = "Dell OptiPlex 7090",
                PcCpu = "i5-11500", PcRam = "16 GB", PcHd = "512 GB SSD",
                IpPlcLocale = imp.IpAddress,
                IpPcHostLocale = imp.IpAddress.Replace(".100", ".10"),
                SwitchRouter = "Hirschmann RS20",
                AccessoRemotoTipo = (seed % 3) switch { 0 => "TeamViewer", 1 => "AnyDesk", _ => "VPN aziendale" },
                NasIp = opz != "A" ? "192.168.10.50" : null,
                NasCapacita = opz != "A" ? "2 TB" : null,
            });

            // Allegato C — Configurazione accesso remoto
            db.ConfigurazioniAccessoRemoto.Add(new ConfigurazioneAccessoRemoto
            {
                CarePlanId = cpp.Id,
                Strumento = (seed % 3) switch { 0 => "TeamViewer", 1 => "AnyDesk", _ => "VPN aziendale" },
                IdIndirizzo = $"ED-RMT-{seed:D4}",
                PortaPlcEthernetIp = 44818,
                IpPlcLocale = imp.IpAddress,
                IpPcHostLocale = imp.IpAddress.Replace(".100", ".10"),
                IpNasBackup = opz != "A" ? "192.168.10.50" : null,
                CredenzialiCustodite = "Vault Elettrondata",
                DataConfigIniziale = cpp.Decorrenza,
                TecnicoVerifica = "Agostino Pio Calasanzio",
                DataVerifica = new DateTime(2026, 1, 5, 14, 0, 0, DateTimeKind.Utc),
                Sospeso = false,
            });

            // Allegato D — Protocollo backup autonomo (solo per opzioni B e C)
            if (opz == "B" || opz == "C")
            {
                db.ProtocolliBackupAutonomo.Add(new ProtocolloBackupAutonomo
                {
                    CarePlanId = cpp.Id,
                    CopieDaConservare = liv == "Essential" ? 3 : 8,
                    FrequenzaMinima = liv == "Essential" ? "Mensile" : "Settimanale",
                    OrarioConsigliato = "Fuori orario produzione (notte o festivi)",
                    SupportoDestinazione = opz == "B" ? "NAS" : "USB",
                    PosizioneConservazione = opz == "B" ? "NAS locale (separato)" : "USB dedicato",
                    EmailComunicazioneEsito = "supporto@elettrondata.it",
                    ProtocolloAccettato = true,
                    DataAccettazione = cpp.Decorrenza,
                });

                // Allegato D.3 — primi 3 record di registro backup autonomo
                for (int b = 0; b < 3; b++)
                {
                    var dataBackup = cpp.Decorrenza.AddDays((liv == "Essential" ? 30 : 7) * (b + 1));
                    db.RegistroBackupAutonomo.Add(new RegistroBackupAutonomo
                    {
                        CarePlanId = cpp.Id,
                        DataEsecuzione = dataBackup,
                        Eseguito = true,
                        DimensioneFile = $"{1.5m + b * 0.2m:F1} GB",
                        IntegritaVerificata = true,
                        ComunicatoAElettrondata = true,
                        DataComunicazione = DateTime.SpecifyKind(dataBackup.ToDateTime(TimeOnly.MinValue).AddHours(20), DateTimeKind.Utc),
                        NomeFile = $"eBatch_backup_{dataBackup:yyyy-MM-dd}.zip",
                        Tecnico = "Cliente",
                    });
                }
            }

            // Allegato E.1 — Checklist 12-step (tutti spuntati come da onboarding completato)
            int ord = 1;
            foreach (var step in CppCatalogo.ChecklistAttivazioneStandard(cpp.Id))
            {
                step.Eseguita = true;
                step.DataEsecuzione = cpp.DataAttivazioneEffettiva;
                step.Tecnico = "Agostino Pio Calasanzio";
                step.Note = ord switch
                {
                    1 => "Build OS verificata: 19045",
                    2 => "Layer Ethernet/IP v2.4 attivo",
                    11 => opz == "A" ? "N/A — Opzione A" : "Allegato D consegnato e firmato",
                    _ => null,
                };
                step.Ordine = ord++;
                db.ChecklistAttivazione.Add(step);
            }

            // Articolo 5 — Servizi inclusi (9 voci)
            db.ServiziInclusiCpp.AddRange(CppCatalogo.ServiziDiLivello(liv, cpp.Id));

            // Articolo 6.1 — matrice responsabilità per opzione
            db.ResponsabilitaOpzioniCpp.AddRange(CppCatalogo.ResponsabilitaPerOpzione(cpp.Id, liv));

            // Allegato B — KPI semestrali completi (S1 + S2 2026)
            db.KpiSemestrali.AddRange(CppCatalogo.KpiSemestraliPerCarePlan(cpp.Id, 2026, 1, opz));

            // Allegato C.4 — log accesso remoto (3 sessioni di esempio)
            for (int s = 0; s < 3; s++)
            {
                var inizio = new DateTime(2026, 1 + s, 10 + s, 9, 30, 0, DateTimeKind.Utc);
                db.LogAccessoRemoto.Add(new LogAccessoRemoto
                {
                    CarePlanId = cpp.Id,
                    Inizio = inizio, Fine = inizio.AddMinutes(45),
                    Tecnico = (s % 2 == 0) ? "a.ferrari" : "l.desantis",
                    Strumento = (seed % 3) switch { 0 => "TeamViewer", 1 => "AnyDesk", _ => "VPN aziendale" },
                    AttivitaSvolta = s switch
                    {
                        0 => "Configurazione iniziale e test ciclo dosaggio",
                        1 => "Verifica deriva celle di carico e taratura tramite SW",
                        _ => "Aggiornamento layer Ethernet/IP",
                    },
                    IpRemoto = "10.0.0.42",
                });
            }

            // Allegato B.5 — Report semestrale stub (S1 2026)
            db.ReportSemestraliCpp.Add(new ReportSemestraleCpp
            {
                CarePlanId = cpp.Id,
                Anno = 2026, Semestre = 1,
                DataGenerazione = new DateOnly(2026, 7, 25),
                ResponsabileReportistica = "Agostino Pio Calasanzio",
                SemaforoStato = "verde",
                CommentoStato = "Stato generale del sistema regolare. Nessuna anomalia critica rilevata nel semestre.",
                AttivitaEseguite = "1) Manutenzione semestrale parametri pesatura\n2) Verifica celle di carico via software\n3) Monitoraggio remoto\n4) Backup verificati " + (opz == "A" ? "(Elettrondata)" : "(Cliente)"),
                Raccomandazioni = "Mantenere il livello di servizio corrente. " + (liv == "Essential" ? "Eventuale upgrade a Professional consigliato." : ""),
                PianoProssimoSemestre = "Manutenzione semestrale calendarizzata per " + cpp.ProssimaManutenzioneSemestrale + ". Check-up annuale per " + cpp.ProssimoCheckUpAnnuale + ".",
            });
        }
        db.SaveChanges();
    }

    // ─── Variabili di sistema (singleton) ───────────────────────────────────
    private void SeedVariabiliSistema()
    {
        if (db.VariabiliSistema.Any()) return;
        db.VariabiliSistema.Add(new VariabiliSistema
        {
            Id = 1,
            HeartbeatTimeoutMinuti = 5,
            RetentionLogSitoGiorni = 365,
            RetentionLogEbatchGiorni = 90,
            BackupSpecialeFrequenzaGiorni = 30,
            SogliaScadenzaLicenza = 90,
            MittenteSolleciti = "amministrazione@elettrondata.it",
            CcSolleciti = "",
            PreavvisoDisdettaCppGiorni = 60,
            ModificatoDa = "system",
            ModificatoIl = DateTime.UtcNow,
        });
    }

    // ─── Utenti applicativi (Identity) ──────────────────────────────────────
    private async Task SeedUtentiAsync()
    {
        var defaults = new (string email, string nome, string ruolo, string stato, string? clienteId, string? ultimoAccesso)[]
        {
            ("m.bianchi@elettrondata.it",   "Marco Bianchi",      Ruoli.Admin,           "attivo",   null, "2026-04-29 09:14"),
            ("a.ferrari@elettrondata.it",   "Andrea Ferrari",     Ruoli.Tecnico,         "attivo",   null, "2026-04-29 08:42"),
            ("l.desantis@elettrondata.it",  "Luca De Santis",     Ruoli.Tecnico,         "attivo",   null, "2026-04-28 17:55"),
            ("s.marini@elettrondata.it",    "Silvia Marini",      Ruoli.Amministrazione, "attivo",   null, "2026-04-29 07:30"),
            ("p.tagliabue@elettrondata.it", "Paolo Tagliabue",    Ruoli.Commerciale,     "sospeso",  null, "2026-04-15 11:02"),
            ("c.rinaldi@elettrondata.it",   "Chiara Rinaldi",     Ruoli.Viewer,          "attivo",   null, "2026-04-29 10:01"),
            ("g.pellegrini@elettrondata.it","Giorgio Pellegrini", Ruoli.Tecnico,         "invitato", null, null),
            ("m.rossi@lamierepadane.it",    "Lamiere Padane S.p.A.", Ruoli.Cliente,      "attivo",   "c01","2026-04-29 11:22"),
            ("service@acciaierielombarde.it","Acciaierie Lombarde",  Ruoli.Cliente,      "attivo",   "c03","2026-04-28 14:08"),
            ("benetton@omveneto.it",        "Officine Meccaniche Veneto", Ruoli.Cliente, "invitato", "c02", null),
        };

        foreach (var u in defaults)
        {
            if (await users.FindByEmailAsync(u.email) is not null) continue;
            var au = new ApplicationUser
            {
                UserName = u.email,
                Email = u.email,
                EmailConfirmed = true,
                DisplayName = u.nome,
                Ruolo = u.ruolo,
                Stato = u.stato,
                ClienteId = u.clienteId,
                UltimoAccesso = string.IsNullOrEmpty(u.ultimoAccesso)
                    ? null
                    : DateTime.SpecifyKind(DateTime.Parse(u.ultimoAccesso), DateTimeKind.Utc),
            };
            var res = await users.CreateAsync(au, "ebatch1");
            if (res.Succeeded)
                await users.AddToRoleAsync(au, u.ruolo);
        }
    }
}
