using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using StudentClient.Models;

namespace StudentClient.Services;

public class StudentApiService : IStudentApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StudentApiService> _logger;

    public StudentApiService(IHttpClientFactory factory, ILogger<StudentApiService> logger)
    {
        _httpClient = factory.CreateClient("StudentApi");
        _logger = logger;
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync()
    {
        _logger.LogInformation("Calling Web API: GET api/students");
        using var response = await SendAsync(() => _httpClient.GetAsync("api/students"));
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<Student>>() ?? [];
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Calling Web API: GET api/students/{StudentId}", id);
        using var response = await SendAsync(() => _httpClient.GetAsync($"api/students/{id}"));
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            _logger.LogWarning("Student {StudentId} was not found by Web API (HTTP 404)", id);
            return null;
        }
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<Student>();
    }

    public async Task<Student> CreateAsync(Student student)
    {
        _logger.LogInformation("Calling Web API: POST api/students");
        using var response = await SendAsync(() => _httpClient.PostAsJsonAsync("api/students", student));
        await EnsureSuccessAsync(response);
        if (response.StatusCode != HttpStatusCode.Created)
            throw new StudentApiException(response.StatusCode, "API не вернул ожидаемый ответ 201 Created.");
        return await response.Content.ReadFromJsonAsync<Student>()
            ?? throw new StudentApiException(response.StatusCode, "API вернул пустой ответ при создании студента.");
    }

    public async Task UpdateAsync(Student student)
    {
        _logger.LogInformation("Calling Web API: PUT api/students/{StudentId}", student.Id);
        using var response = await SendAsync(() => _httpClient.PutAsJsonAsync($"api/students/{student.Id}", student));
        await EnsureSuccessAsync(response);
    }

    public async Task DeleteAsync(int id)
    {
        _logger.LogInformation("Calling Web API: DELETE api/students/{StudentId}", id);
        using var response = await SendAsync(() => _httpClient.DeleteAsync($"api/students/{id}"));
        await EnsureSuccessAsync(response);
    }

    public async Task TriggerBadRequestAsync()
    {
        var invalid = new Student { FullName = "", Group = "", Course = 0, Email = "not-an-email" };
        using var response = await SendAsync(() => _httpClient.PostAsJsonAsync("api/students", invalid));
        await EnsureSuccessAsync(response);
    }

    public async Task TriggerServerErrorAsync()
    {
        using var response = await SendAsync(() => _httpClient.GetAsync("api/students/diagnostics/server-error"));
        await EnsureSuccessAsync(response);
    }

    private async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> send)
    {
        try { return await send(); }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not connect to configured Student API");
            throw new StudentApiException(null, "Не удалось связаться с Web API. Проверьте, запущен ли сервер.", ex);
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "The Student API request timed out");
            throw new StudentApiException(null, "Web API не ответил вовремя. Повторите запрос позже.", ex);
        }
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Web API responded with HTTP {StatusCode}", (int)response.StatusCode);
            return;
        }
        var detail = await GetErrorDetailAsync(response);
        var message = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => $"Web API отклонил данные (HTTP 400). {detail}",
            HttpStatusCode.NotFound => "Студент с указанным ID не найден (HTTP 404).",
            HttpStatusCode.InternalServerError => "Web API сообщил о внутренней ошибке (HTTP 500). Повторите запрос позже.",
            _ => $"Web API вернул HTTP {(int)response.StatusCode}. {detail}"
        };
        _logger.LogWarning("Web API returned HTTP {StatusCode}: {Message}", (int)response.StatusCode, message);
        throw new StudentApiException(response.StatusCode, message);
    }

    private static async Task<string> GetErrorDetailAsync(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(json)) return string.Empty;
        try
        {
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;
            if (root.TryGetProperty("detail", out var detail)) return detail.GetString() ?? string.Empty;
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                return string.Join(" ", errors.EnumerateObject().SelectMany(p => p.Value.EnumerateArray()).Select(e => e.GetString()).Where(s => !string.IsNullOrWhiteSpace(s)));
            if (root.TryGetProperty("title", out var title)) return title.GetString() ?? string.Empty;
        }
        catch (JsonException) { }
        return string.Empty;
    }
}
