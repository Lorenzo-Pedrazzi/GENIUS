using System.Collections.Concurrent;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;

namespace EBatchConsole.Services;

/// <summary>
/// Map runtime di route → tipo di componente Razor + estrattore di parametri.
/// Costruita una sola volta scansionando l'assembly per <see cref="RouteAttribute"/>.
/// Usata dal TabHost per istanziare un <see cref="Microsoft.AspNetCore.Components.DynamicComponent"/>
/// dato un URL relativo, mantenendo le pagine vive come tab indipendenti.
/// </summary>
public class RouteResolver
{
    private readonly List<Entry> _routes;

    private record Entry(
        string Template,
        Type ComponentType,
        Regex Regex,
        string[] ParamNames,
        Type?[] ParamTypes); // null = string

    public RouteResolver()
    {
        _routes = new();
        var asm = typeof(RouteResolver).Assembly;
        foreach (var t in asm.GetTypes())
        {
            if (!typeof(IComponent).IsAssignableFrom(t)) continue;
            var attrs = t.GetCustomAttributes<RouteAttribute>().ToArray();
            if (attrs.Length == 0) continue;
            foreach (var a in attrs)
            {
                _routes.Add(BuildEntry(a.Template, t));
            }
        }
        // Ordino: rotte più specifiche (più segmenti, meno parametri) prima.
        _routes.Sort((a, b) =>
        {
            var sa = a.Template.Split('/').Length;
            var sb = b.Template.Split('/').Length;
            if (sa != sb) return sb - sa;
            return a.ParamNames.Length - b.ParamNames.Length;
        });
    }

    private static Entry BuildEntry(string template, Type t)
    {
        // Trasforma "/impianto/{ImpiantoId}/collaudo" in regex
        // e cattura nomi parametro + tipi (int|string).
        var paramNames = new List<string>();
        var paramTypes = new List<Type?>();
        var pattern = "^" + Regex.Replace(template, @"\{(\*?)([A-Za-z_][A-Za-z0-9_]*)(?::(\w+))?\}",
            m =>
            {
                bool catchAll = m.Groups[1].Value == "*";
                paramNames.Add(m.Groups[2].Value);
                var typeKw = m.Groups[3].Value;
                paramTypes.Add(typeKw switch
                {
                    "int" => typeof(int),
                    "long" => typeof(long),
                    "guid" => typeof(Guid),
                    "bool" => typeof(bool),
                    _ => null,
                });
                return catchAll ? "(.*)" : "([^/]+)";
            }) + "/?$";
        return new Entry(template, t, new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.Compiled),
            paramNames.ToArray(), paramTypes.ToArray());
    }

    /// <summary>
    /// Trova il componente che gestisce <paramref name="path"/> (es. "/impianto/i001/collaudo").
    /// Restituisce null se nessuna route matcha.
    /// </summary>
    public RouteMatch? Resolve(string path)
    {
        if (string.IsNullOrEmpty(path)) path = "/";
        if (!path.StartsWith("/")) path = "/" + path;
        var qIdx = path.IndexOf('?');
        if (qIdx >= 0) path = path[..qIdx];
        if (path.Length > 1) path = path.TrimEnd('/');

        foreach (var e in _routes)
        {
            var m = e.Regex.Match(path);
            if (!m.Success) continue;
            var pars = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < e.ParamNames.Length; i++)
            {
                var raw = Uri.UnescapeDataString(m.Groups[i + 1].Value);
                pars[e.ParamNames[i]] = ConvertParam(raw, e.ParamTypes[i]);
            }
            return new RouteMatch(e.ComponentType, pars);
        }
        return null;
    }

    private static object? ConvertParam(string raw, Type? type)
    {
        if (type is null || type == typeof(string)) return raw;
        if (type == typeof(int)) return int.TryParse(raw, out var i) ? i : 0;
        if (type == typeof(long)) return long.TryParse(raw, out var l) ? l : 0L;
        if (type == typeof(Guid)) return Guid.TryParse(raw, out var g) ? g : Guid.Empty;
        if (type == typeof(bool)) return bool.TryParse(raw, out var b) && b;
        return raw;
    }
}

/// <summary>Risultato di <see cref="RouteResolver.Resolve"/>: tipo + dizionario di parametri.</summary>
public record RouteMatch(Type ComponentType, IReadOnlyDictionary<string, object?> Parameters);
