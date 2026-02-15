using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using EmployeeApp.Models;

namespace EmployeeApp.Services;

public class AppointmentApiService
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public AppointmentApiService(string baseUrl = "http://localhost:3000")
    {
        _baseUrl = baseUrl.TrimEnd('/');
        _http = new HttpClient { BaseAddress = new Uri(_baseUrl) };
        _http.DefaultRequestHeaders.Add("Accept", "application/json");
    }

    public async Task<List<Appointment>> GetAppointmentsAsync(CancellationToken ct = default)
    {
        var response = await _http.GetAsync("/api/appointments", ct);
        response.EnsureSuccessStatusCode();
        var list = await response.Content.ReadFromJsonAsync<List<Appointment>>(ct);
        return list ?? new List<Appointment>();
    }

    public async Task<bool> ApproveAppointmentAsync(string id, CancellationToken ct = default)
    {
        var body = new { status = "approved" };
        var json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var request = new HttpRequestMessage(HttpMethod.Patch, $"/api/appointments/{id}") { Content = content };
        var response = await _http.SendAsync(request, ct);
        return response.IsSuccessStatusCode;
    }
}
