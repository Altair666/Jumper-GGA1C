using System;
using System.IO;
using System.Threading.Tasks;
using GGA1C.Sync.Fonts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace GGA1C.Sync.Blazor.Fonts;

/// <summary>
/// <c>GET /fonts/file/{имя}</c> — файл шрифта из хранилища (П17): его подключает канва редактора
/// через <c>@font-face</c> и страница «Шрифты» для предпросмотра. Только для вошедших. Без
/// <c>no-cache</c> обновлённый файл под тем же именем не подхватился бы без перезапуска страницы.
/// </summary>
public static class FontsFileEndpoint
{
    public static IEndpointConventionBuilder MapFontsFile(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/fonts/file/{fileName}", async (string fileName, HttpContext context) =>
        {
            var store = context.RequestServices.GetRequiredService<IFontStore>();
            Stream stream;
            try
            {
                stream = await store.OpenAsync(fileName);
            }
            catch (FileNotFoundException)
            {
                return Results.NotFound();
            }

            var contentType = Path.GetExtension(fileName).EndsWith(".otf", StringComparison.OrdinalIgnoreCase)
                ? "font/otf"
                : "font/ttf";
            var headers = context.Response.Headers;
            headers.CacheControl = "no-cache";
            headers.XContentTypeOptions = "nosniff";
            return Results.Stream(stream, contentType);
        }).RequireAuthorization();
}
