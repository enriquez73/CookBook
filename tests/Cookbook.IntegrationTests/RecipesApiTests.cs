using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cookbook.Domain.Entities;
using Cookbook.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Cookbook.IntegrationTests;

public sealed class RecipesApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object NewRecipe(string title, string fn = "WhiteRice", int minutes = 20, int servings = 2,
        string[]? tags = null) => new
    {
        title, description = "Descrizione", servings, riceCups = 1, cookingTimeMinutes = minutes,
        cookerFunction = fn, usesSteamer = false,
        ingredients = new[] { new { name = "Riso", quantity = "1 tazza" } },
        steps = new[] { "Lava il riso", "Avvia il programma" },
        tags = tags ?? ["veloce"]
    };

    private async Task<JsonElement> CreateAsync(object body)
    {
        var res = await _client.PostAsJsonAsync("/api/recipes", body);
        Assert.Equal(HttpStatusCode.Created, res.StatusCode);
        return await res.Content.ReadFromJsonAsync<JsonElement>();
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync("/health")).StatusCode);
    }

    [Fact]
    public async Task Crud_RoundTrip()
    {
        var created = await CreateAsync(NewRecipe("Riso bianco semplice"));
        var id = created.GetProperty("id").GetGuid();
        Assert.Equal("WhiteRice", created.GetProperty("cookerFunction").GetString());
        Assert.Equal(2, created.GetProperty("steps").GetArrayLength());

        var update = await _client.PutAsJsonAsync($"/api/recipes/{id}", NewRecipe("Riso integrale", "BrownRice", 45, tags: ["nuovo-tag"]));
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var got = await _client.GetFromJsonAsync<JsonElement>($"/api/recipes/{id}");
        Assert.Equal("Riso integrale", got.GetProperty("title").GetString());
        Assert.Equal("BrownRice", got.GetProperty("cookerFunction").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/recipes/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/recipes/{id}")).StatusCode);
    }

    [Fact]
    public async Task Create_RejectsMoreThanMaxServings()
    {
        var res = await _client.PostAsJsonAsync("/api/recipes", NewRecipe("Troppo", servings: 101));
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task List_FiltersBySearchFunctionAndTag()
    {
        await CreateAsync(NewRecipe("Porridge di avena", "Porridge", 30, 2, ["colazione"]));
        await CreateAsync(NewRecipe("Verdure al vapore", "Steam", 15, 2, ["vapore"]));

        async Task<JsonElement> Query(string q) => await _client.GetFromJsonAsync<JsonElement>("/api/recipes" + q);

        Assert.Equal(1, (await Query("?search=avena")).GetArrayLength());
        Assert.Equal(1, (await Query("?cookerFunction=Steam&tag=vapore")).GetArrayLength());
        Assert.Equal(0, (await Query("?cookerFunction=Porridge&maxMinutes=10")).GetArrayLength());
    }

    [Fact]
    public async Task Media_UploadPhotoAndVideoUrl_ThenServeAndDelete()
    {
        var id = (await CreateAsync(NewRecipe("Con foto"))).GetProperty("id").GetGuid();

        var png = new ByteArrayContent(Png);
        png.Headers.ContentType = new("image/png");
        var form = new MultipartFormDataContent { { png, "file", "foto.png" } };
        var up = await _client.PostAsync($"/api/recipes/{id}/media", form);
        Assert.Equal(HttpStatusCode.Created, up.StatusCode);
        var media = await up.Content.ReadFromJsonAsync<JsonElement>();
        var url = media.GetProperty("url").GetString()!;
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(url)).StatusCode);

        var vid = await _client.PostAsJsonAsync($"/api/recipes/{id}/media/video-url",
            new { url = "https://www.youtube.com/watch?v=abc", caption = "Tutorial" });
        Assert.Equal(HttpStatusCode.Created, vid.StatusCode);

        var summary = (await _client.GetFromJsonAsync<JsonElement>("/api/recipes"))
            .EnumerateArray().First(r => r.GetProperty("id").GetGuid() == id);
        Assert.Equal(url, summary.GetProperty("coverUrl").GetString());
        Assert.True(summary.GetProperty("hasVideo").GetBoolean());

        var mediaId = media.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/recipes/{id}/media/{mediaId}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url)).StatusCode);
    }

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 1, 2, 3];

    private async Task<HttpResponseMessage> UploadAsync(Guid id, byte[] bytes, string contentType, string? caption = null)
    {
        var content = new ByteArrayContent(bytes);
        content.Headers.ContentType = new(contentType);
        var form = new MultipartFormDataContent { { content, "file", "file.bin" } };
        var query = caption is null ? "" : "?caption=" + Uri.EscapeDataString(caption);
        return await _client.PostAsync($"/api/recipes/{id}/media{query}", form);
    }

    private static async Task AssertValidationError(HttpResponseMessage res, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var body = await res.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("errors").TryGetProperty(field, out _), $"Manca l'errore su '{field}'.");
    }

    [Fact]
    public async Task Create_RejectsTooLongTextsWithValidationProblem()
    {
        var longText = new string('a', 4001);
        object Recipe(string? description = null, string name = "Riso", string quantity = "1", string step = "Lava") => new
        {
            title = "Troppo lungo", description = description ?? "Descrizione", servings = 2, riceCups = 1,
            cookingTimeMinutes = 20, cookerFunction = "WhiteRice", usesSteamer = false,
            ingredients = new[] { new { name, quantity } }, steps = new[] { step }, tags = Array.Empty<string>()
        };

        await AssertValidationError(await _client.PostAsJsonAsync("/api/recipes", Recipe(description: longText)), "description");
        await AssertValidationError(await _client.PostAsJsonAsync("/api/recipes", Recipe(name: new string('a', 201))), "ingredients");
        await AssertValidationError(await _client.PostAsJsonAsync("/api/recipes", Recipe(quantity: new string('a', 101))), "ingredients");
        await AssertValidationError(await _client.PostAsJsonAsync("/api/recipes", Recipe(step: longText)), "steps");

        var id = (await CreateAsync(NewRecipe("Media con testi lunghi"))).GetProperty("id").GetGuid();
        await AssertValidationError(await UploadAsync(id, Png, "image/png", new string('a', 301)), "caption");
        await AssertValidationError(await _client.PostAsJsonAsync($"/api/recipes/{id}/media/video-url",
            new { url = "https://example.com/" + new string('a', 2000) }), "url");
        await AssertValidationError(await _client.PostAsJsonAsync($"/api/recipes/{id}/media/video-url",
            new { url = "https://example.com/v", caption = new string('a', 301) }), "caption");
    }

    [Fact]
    public async Task Media_RejectsPhotoWhoseBytesAreNotAnImage()
    {
        var id = (await CreateAsync(NewRecipe("Foto finta"))).GetProperty("id").GetGuid();
        await AssertValidationError(await UploadAsync(id, "<html>non sono un png</html>"u8.ToArray(), "image/png"), "file");
        var got = await _client.GetFromJsonAsync<JsonElement>($"/api/recipes/{id}");
        Assert.Equal(0, got.GetProperty("media").GetArrayLength());
    }

    [Fact]
    public async Task Media_OrderStaysUniqueAfterDeletion()
    {
        var id = (await CreateAsync(NewRecipe("Ordine media"))).GetProperty("id").GetGuid();
        async Task<Guid> AddVideo(string caption)
        {
            var res = await _client.PostAsJsonAsync($"/api/recipes/{id}/media/video-url",
                new { url = "https://example.com/" + caption, caption });
            Assert.Equal(HttpStatusCode.Created, res.StatusCode);
            return (await res.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        }

        var first = await AddVideo("primo");
        await AddVideo("secondo");
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/recipes/{id}/media/{first}")).StatusCode);
        await AddVideo("terzo");

        // Con Order = Media.Count "terzo" prendeva lo stesso ordine di "secondo" (1).
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CookbookDbContext>();
        var orders = await db.Set<RecipeMedia>()
            .Where(m => m.RecipeId == id).OrderBy(m => m.Order).Select(m => new { m.Caption, m.Order }).ToListAsync();
        Assert.Equal(["secondo", "terzo"], orders.Select(o => o.Caption));
        Assert.Equal(orders.Count, orders.Select(o => o.Order).Distinct().Count());
    }

    [Fact]
    public async Task Media_RejectsUnsupportedFile()
    {
        var id = (await CreateAsync(NewRecipe("Con exe"))).GetProperty("id").GetGuid();
        var bin = new ByteArrayContent([1, 2, 3]);
        bin.Headers.ContentType = new("application/x-msdownload");
        var res = await _client.PostAsync($"/api/recipes/{id}/media", new MultipartFormDataContent { { bin, "file", "a.exe" } });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }
}
