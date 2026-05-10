using EBatchConsole.Domain;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace EBatchConsole.Services;

public interface IPdfService
{
    /// <summary>Genera un PDF di sollecito di pagamento per il contratto/licenza.</summary>
    byte[] GeneraSollecitoPagamento(Cliente cliente, Impianto? impianto, ContrattoSnap contratto);
}

/// <summary>Snapshot per la generazione PDF (funziona sia per Contratto che per Licenza adattata).</summary>
public record ContrattoSnap(
    string Tipo, string Stato, decimal Prezzo,
    DateOnly DataAttivazione, DateOnly DataScadenza,
    bool Pagato, int Solleciti);

public class PdfService : IPdfService
{
    static PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GeneraSollecitoPagamento(Cliente cliente, Impianto? impianto, ContrattoSnap c)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(40);
                page.Size(PageSizes.A4);
                page.DefaultTextStyle(t => t.FontFamily("Helvetica").FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Row(r =>
                    {
                        r.RelativeItem().Text(text =>
                        {
                            text.Span("ELETTRONDATA SRL").Bold().FontSize(14);
                            text.EmptyLine();
                            text.Span("Via Esempio 1 · 20100 Milano").FontSize(9).FontColor(Colors.Grey.Darken1);
                            text.EmptyLine();
                            text.Span("P.IVA 01234567890 · amministrazione@elettrondata.it").FontSize(9).FontColor(Colors.Grey.Darken1);
                        });
                        r.ConstantItem(180).AlignRight().Text(text =>
                        {
                            text.Span("SOLLECITO DI PAGAMENTO").Bold().FontSize(11);
                            text.EmptyLine();
                            text.Span($"N. {DateTime.UtcNow:yyyyMMddHHmmss}").FontSize(9);
                            text.EmptyLine();
                            text.Span($"Data: {DateTime.UtcNow:dd/MM/yyyy}").FontSize(9);
                        });
                    });
                    col.Item().PaddingVertical(8).LineHorizontal(0.6f).LineColor(Colors.Grey.Lighten1);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Spacing(12);

                    col.Item().Text(text =>
                    {
                        text.Span("Spett.le ").FontSize(10);
                        text.Span(cliente.RagSoc).Bold();
                        text.EmptyLine();
                        text.Span($"alla c.a. {cliente.Referente}").FontSize(10);
                        text.EmptyLine();
                        text.Span($"P. IVA {cliente.Piva}").FontSize(9).FontColor(Colors.Grey.Darken1);
                    });

                    col.Item().Text("Oggetto: sollecito di pagamento contratto").Bold();

                    col.Item().Text(t =>
                    {
                        t.Span("Con la presente Vi sollecitiamo il pagamento del contratto di seguito riepilogato. Risulta a oggi ");
                        t.Span(c.Pagato ? "pagato " : "non saldato ").Bold();
                        t.Span("nei nostri sistemi.");
                    });

                    col.Item().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(10).Column(box =>
                    {
                        box.Spacing(4);
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Tipo contratto").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text(c.Tipo).Bold();
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Riferimento impianto").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text($"{impianto?.Nome ?? "—"} ({impianto?.Id ?? "—"})");
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Importo").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text($"€ {c.Prezzo.ToString("N2", new System.Globalization.CultureInfo("it-IT"))} + IVA").Bold();
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Data attivazione").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text(c.DataAttivazione.ToString("dd/MM/yyyy"));
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Data scadenza").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text(c.DataScadenza.ToString("dd/MM/yyyy")).Bold();
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Stato").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text(c.Pagato ? "PAGATO" : "NON SALDATO").Bold().FontColor(c.Pagato ? Colors.Green.Darken1 : Colors.Red.Darken1);
                        });
                        box.Item().Row(r =>
                        {
                            r.RelativeItem().Text("Solleciti precedenti").FontColor(Colors.Grey.Darken2);
                            r.RelativeItem(2).Text(c.Solleciti.ToString());
                        });
                    });

                    col.Item().Text(
                        "Vi preghiamo di provvedere al saldo entro 7 giorni lavorativi dalla ricezione della presente. " +
                        "Qualora il pagamento sia già stato eseguito, Vi preghiamo di considerare nulla questa comunicazione " +
                        "e di trasmetterci copia della contabile.");

                    col.Item().PaddingTop(10).Text(
                        "Per qualsiasi chiarimento può contattarci all'indirizzo amministrazione@elettrondata.it " +
                        "o al numero +39 030 1234567.");

                    col.Item().PaddingTop(20).Text("Cordiali saluti,").Bold();
                    col.Item().Text("Amministrazione Elettrondata S.r.l.").Italic();
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Documento amministrativo · pag. ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    t.CurrentPageNumber().FontSize(8);
                    t.Span(" / ").FontSize(8);
                    t.TotalPages().FontSize(8);
                });
            });
        });

        return doc.GeneratePdf();
    }
}
