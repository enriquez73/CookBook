using Cookbook.Domain.Entities;

namespace Cookbook.Api.Endpoints;

public sealed record IngredientDto(string Name, string? Quantity, string? Group = null);

/// <summary>Valori nutrizionali per porzione; ogni campo è facoltativo.</summary>
public sealed record NutritionDto(
    int? CaloriesKcal,
    double? ProteinG,
    double? CarbohydratesG,
    double? SugarsG,
    double? FatG,
    double? SaturatedFatG,
    double? FiberG,
    double? SodiumMg);

public sealed record MediaDto(Guid Id, MediaKind Kind, string Url, string? Caption);

public sealed record RecipeRequest(
    string Title,
    string? Description,
    int Servings,
    decimal RiceCups,
    int CookingTimeMinutes,
    CookerFunction? CookerFunction,
    bool UsesSteamer,
    List<IngredientDto>? Ingredients,
    List<string>? Steps,
    List<string>? Tags,
    List<string>? CookingAppliances = null,
    string? CookingAppliance = null,
    List<Guid?>? StepIds = null,
    NutritionDto? Nutrition = null);

/// <summary>Attrezzatura di cottura; <c>Slug</c> è l'identificatore usato da filtri e ricette.</summary>
public sealed record CookingApplianceDto(string Slug, string Name, bool RequiresCookerFunction);

/// <summary>Nuova attrezzatura. Se <c>Slug</c> è omesso viene ricavato dal nome.</summary>
public sealed record CookingApplianceRequest(string Name, string? Slug = null, bool RequiresCookerFunction = false);

/// <summary>Descrive un passaggio della ricetta e l'eventuale immagine associata.</summary>
public sealed record RecipeStepDto(Guid Id, string Text, string? ImageUrl);

public sealed record RecipeSummaryDto(
    Guid Id,
    string Title,
    string? Description,
    int Servings,
    int CookingTimeMinutes,
    CookerFunction? CookerFunction,
    bool UsesSteamer,
    List<string> Tags,
    string? CoverUrl,
    bool HasVideo,
    string CookingAppliance,
    List<string> CookingAppliances);

public sealed record RecipeDetailDto(
    Guid Id,
    string Title,
    string? Description,
    int Servings,
    decimal RiceCups,
    int CookingTimeMinutes,
    CookerFunction? CookerFunction,
    bool UsesSteamer,
    List<IngredientDto> Ingredients,
    List<string> Steps,
    List<RecipeStepDto> StepDetails,
    List<string> Tags,
    List<MediaDto> Media,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    string CookingAppliance,
    List<string> CookingAppliances,
    NutritionDto? Nutrition = null);

public sealed record VideoUrlRequest(string Url, string? Caption);

public sealed record ImageUrlRequest(string Url, string? Caption);
