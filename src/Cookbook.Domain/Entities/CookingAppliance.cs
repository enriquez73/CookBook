namespace Cookbook.Domain.Entities;

/// <summary>Attrezzatura usata in uno o più passaggi della ricetta, gestita da database.</summary>
public sealed class CookingAppliance
{
    public const int MaxSlugLength = 60;
    public const int MaxNameLength = 100;

    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Identificatore stabile e leggibile (es. "rice-cooker"), usato in URL, filtri e payload.</summary>
    public string Slug { get; set; } = string.Empty;

    /// <summary>Nome visualizzato (es. "Cuociriso").</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Se true le ricette che la usano devono indicare anche un programma (<see cref="CookerFunction"/>).</summary>
    public bool RequiresCookerFunction { get; set; }
}
