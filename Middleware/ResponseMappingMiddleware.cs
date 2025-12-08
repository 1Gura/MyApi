using System.Text.Json;
using Mapster;

public class ResponseMappingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JsonSerializerOptions _jsonOptions;

    public ResponseMappingMiddleware(RequestDelegate next)
    {
        _next = next;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBody = context.Response.Body;

        await using var buffer = new MemoryStream();
        context.Response.Body = buffer;

        // выполняем следующий middleware/контроллер
        await _next(context);

        // возвращаемся в начало buffer
        buffer.Seek(0, SeekOrigin.Begin);

        string json = await new StreamReader(buffer).ReadToEndAsync();

        // если тело пустое — просто отдать назад
        if (string.IsNullOrWhiteSpace(json))
        {
            buffer.Seek(0, SeekOrigin.Begin);
            await buffer.CopyToAsync(originalBody);
            context.Response.Body = originalBody;
            return;
        }

        object? model;

        try
        {
            // десериализация в object
            model = JsonSerializer.Deserialize<object>(json, _jsonOptions);
        }
        catch
        {
            buffer.Seek(0, SeekOrigin.Begin);
            await buffer.CopyToAsync(originalBody);
            context.Response.Body = originalBody;
            return;
        }

        // Маппим к нужному DTO (Mapster сам определит)
        var mapped = model.Adapt<object>();

        // сериализация в JSON
        string mappedJson = JsonSerializer.Serialize(mapped, _jsonOptions);

        context.Response.ContentLength = mappedJson.Length;

        // возвращаем ответ
        context.Response.Body = originalBody;
        await context.Response.WriteAsync(mappedJson);
    }
}
