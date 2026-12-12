using Apex.Events.Dtos;
using Apex.Venues.Dtos;

namespace Apex.Events.Services;

/// <summary>
/// 'Typed client'
/// https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients
/// Here we set all the shortcuts for the API to use.
/// Each method corresponds to an endpoint in the API, and pulls JSON data from teh DTOs
/// Each wrapped in a try/catch
/// </summary>
public class VenuesService
{
    // Initailze the HttpClient.
    private readonly HttpClient _httpClient;

    public VenuesService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Get all event types from the API
    public async Task<List<EventTypeDto>?> GetEventTypesAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<EventTypeDto>>("api/EventTypes");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get venue codes from the API
    public async Task<List<Venues.Dtos.VenueDto>?> GetVenuesAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<Venues.Dtos.VenueDto>>("api/Venues");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get available venues from the API
    public async Task<List<AvailabilityDto>?> GetAvailabilityAsync(string eventType, DateTime beginDate, DateTime? endDate = null)
    {
        try
        {
            var url = $"api/Availability?eventType={Uri.EscapeDataString(eventType)}&beginDate={beginDate:yyyy-MM-dd}";
            if (endDate.HasValue)
            {
                url += $"&endDate={endDate.Value:yyyy-MM-dd}";
            }
            return await _httpClient.GetFromJsonAsync<List<AvailabilityDto>>(url);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    //  Get a specific venue by ID from the API
    public async Task<ReservationGetDto?> GetReservationAsync(string reference)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<ReservationGetDto>($"api/Reservations/{Uri.EscapeDataString(reference)}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Create a new reservation by sending a POST request to the API
    public async Task<ReservationGetDto?> CreateReservationAsync(Apex.Events.Dtos.ReservationPostDto reservation)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Reservations", reservation);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<ReservationGetDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Delete an existing reservation by sending a PUT request to the API
    public async Task<bool> DeleteReservationAsync(string reference)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/Reservations/{Uri.EscapeDataString(reference)}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
