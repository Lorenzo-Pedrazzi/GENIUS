using EBatchConsole.Services;
using Microsoft.AspNetCore.Mvc;

namespace EBatchConsole.Endpoints;

public static class FileEndpoints
{
    public static IEndpointRouteBuilder MapFileEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/files/{id:int}/download",
                async ([FromRoute] int id, [FromServices] IFilesService svc) =>
        {
            var f = await svc.GetAsync(id);
            if (f is null) return Results.NotFound();
            if (f.Contenuto is null || f.Contenuto.Length == 0)
                return Results.NotFound("File senza contenuto binario (mock seed).");
            return Results.File(f.Contenuto, contentType: ContentType(f.Tipo), fileDownloadName: f.Nome);
        }).RequireAuthorization();

        return endpoints;
    }

    private static string ContentType(string tipo) => tipo.ToLowerInvariant() switch
    {
        "pdf" => "application/pdf",
        "csv" => "text/csv",
        "zip" => "application/zip",
        "img" or "jpg" or "jpeg" => "image/jpeg",
        "png" => "image/png",
        _ => "application/octet-stream",
    };
}
