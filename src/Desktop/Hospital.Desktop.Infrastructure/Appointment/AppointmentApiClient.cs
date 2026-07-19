using System.Net.Http;
using System.Net.Http.Json;
using Hospital.Application.Appointment.Models;
using Hospital.Application.MasterData.Models;
using Hospital.Domain.Appointment.Common;

namespace Hospital.Desktop.Infrastructure.Appointment;

public interface IAppointmentApiClient
{
    Task<PagedResult<AppointmentDto>?> SearchAppointmentsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default);

    Task<CalendarProjectionDto?> GetCalendarProjectionAsync(Guid doctorProfileId, DateTime date, CancellationToken cancellationToken = default);

    Task<AppointmentDto?> BookAppointmentAsync(BookAppointmentRequest request, CancellationToken cancellationToken = default);

    Task TransitionStatusAsync(Guid appointmentId, AppointmentStatus status, string? reason = null, CancellationToken cancellationToken = default);

    Task CancelAppointmentAsync(Guid appointmentId, CancelledByCategory category, string? note = null, CancellationToken cancellationToken = default);
}

public sealed class AppointmentApiClient(HttpClient httpClient, Authentication.ITokenStore tokenStore) : IAppointmentApiClient
{
    private void EnsureAuthorizationHeader()
    {
        if (tokenStore.AccessToken is not null)
        {
            httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenStore.AccessToken);
        }
    }

    public async Task<PagedResult<AppointmentDto>?> SearchAppointmentsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<PagedResult<AppointmentDto>>($"api/v1/appointments?pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={searchTerm}", cancellationToken);
    }

    public async Task<CalendarProjectionDto?> GetCalendarProjectionAsync(Guid doctorProfileId, DateTime date, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        return await httpClient.GetFromJsonAsync<CalendarProjectionDto>($"api/v1/appointments/calendar?doctorProfileId={doctorProfileId}&date={date:yyyy-MM-dd}", cancellationToken);
    }

    public async Task<AppointmentDto?> BookAppointmentAsync(BookAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PostAsJsonAsync("api/v1/appointments", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AppointmentDto>(cancellationToken: cancellationToken);
    }

    public async Task TransitionStatusAsync(Guid appointmentId, AppointmentStatus status, string? reason = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.PutAsJsonAsync($"api/v1/appointments/{appointmentId}/status?status={status}&reason={reason}", new { }, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task CancelAppointmentAsync(Guid appointmentId, CancelledByCategory category, string? note = null, CancellationToken cancellationToken = default)
    {
        EnsureAuthorizationHeader();
        HttpResponseMessage response = await httpClient.DeleteAsync($"api/v1/appointments/{appointmentId}/cancel?category={category}&note={note}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
