using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Cookbook.Domain.Entities;
using Cookbook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Endpoints;

public static partial class CookingAppliancesEndpoints
{
    public static IEndpointRouteBuilder MapCookingAppliancesEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/cooking-appliances");
        g.MapGet("/", List)
            .WithName("ListCookingAppliances")
            .WithSummary("Elenca le attrezzature di cottura")
            .Produces<List<CookingApplianceDto>>();
        g.MapPost("/", Create)
            .WithName("CreateCookingAppliance")
            .WithSummary("Crea un'attrezzatura di cottura")
            .Produces<CookingApplianceDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);
        g.MapDelete("/{slug}", Delete)
            .WithName("DeleteCookingAppliance")
            .WithSummary("Rimuove un'attrezzatura non utilizzata da nessuna ricetta")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
        return app;
    }

    private static async Task<IResult> List(CookbookDbContext db) =>
        Results.Ok(await db.CookingAppliances.AsNoTracking().OrderBy(a => a.Name).Select(a => new CookingApplianceDto(a.Slug, a.Name, a.RequiresCookerFunction)).ToListAsync());

    private static async Task<IResult> Create(CookingApplianceRequest req, CookbookDbContext db)
    {
        var name = req.Name?.Trim() ?? string.Empty;
        var slug = string.IsNullOrWhiteSpace(req.Slug) ? Slugify(name) : req.Slug.Trim();

        var errors = new Dictionary<string, string[]>();
        if (name.Length == 0) errors["name"] = ["Il nome è obbligatorio."];
        else if (name.Length > CookingAppliance.MaxNameLength)
            errors["name"] = [$"Il nome è troppo lungo (max {CookingAppliance.MaxNameLength})."];
        if (slug.Length == 0 || slug.Length > CookingAppliance.MaxSlugLength || !SlugPattern().IsMatch(slug))
            errors["slug"] = [$"Lo slug deve usare solo minuscole, numeri e trattini (max {CookingAppliance.MaxSlugLength})."];
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        if (await db.CookingAppliances.AnyAsync(a => a.Slug == slug))
            return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Slug già esistente.",
                detail: $"Esiste già un'attrezzatura con slug '{slug}'.");
        if (await db.CookingAppliances.AnyAsync(a => a.Name.ToLower() == name.ToLower()))
            return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Nome già esistente.",
                detail: $"Esiste già un'attrezzatura chiamata '{name}'.");

        var appliance = new CookingAppliance { Slug = slug, Name = name, RequiresCookerFunction = req.RequiresCookerFunction };
        db.CookingAppliances.Add(appliance);
        await db.SaveChangesAsync();
        return Results.Created($"/api/cooking-appliances/{appliance.Slug}", ToDto(appliance));
    }

    private static async Task<IResult> Delete(string slug, CookbookDbContext db)
    {
        var appliance = await db.CookingAppliances.FirstOrDefaultAsync(a => a.Slug == slug);
        if (appliance is null) return Results.NotFound();

        var recipes = await db.Set<RecipeCookingAppliance>().CountAsync(x => x.ApplianceId == appliance.Id);
        if (recipes > 0)
            return Results.Problem(statusCode: StatusCodes.Status409Conflict, title: "Attrezzatura in uso.",
                detail: $"L'attrezzatura è usata da {recipes} ricette: rimuovila prima dalle ricette.");

        db.CookingAppliances.Remove(appliance);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    internal static CookingApplianceDto ToDto(CookingAppliance a) => new(a.Slug, a.Name, a.RequiresCookerFunction);

    /// <summary>"Friggitrice ad aria" → "friggitrice-ad-aria".</summary>
    internal static string Slugify(string name)
    {
        var sb = new StringBuilder();
        foreach (var c in name.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
            if (c is >= 'a' and <= 'z' or >= '0' and <= '9') sb.Append(c);
            else if (c is >= 'A' and <= 'Z') sb.Append(char.ToLowerInvariant(c));
            else if (sb.Length > 0 && sb[^1] != '-') sb.Append('-');
        }
        return sb.ToString().Trim('-');
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex SlugPattern();
}
