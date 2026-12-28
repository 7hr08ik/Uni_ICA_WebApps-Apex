using Apex.Events.Dtos;

namespace Apex.Events.Services;

/// <summary>
/// 'Typed client'
/// https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients
/// Here we set all the shortcuts for the API to use.
/// Each method corresponds to an endpoint in the API, and pulls JSON data from teh DTOs
/// Each wrapped in a try/catch
/// </summary>
public class CateringService
{
    // Initailze the HttpClient.
    private readonly HttpClient _httpClient;

    public CateringService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Get all menus from the API
    public async Task<List<MenuDto>?> GetMenusAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<MenuDto>>("api/Menus");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get a specific menu by ID from the API
    public async Task<MenuDto?> GetMenuAsync(int menuId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<MenuDto>($"api/Menus/{menuId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Create a new menu by sending a POST request to the API
    public async Task<MenuDto?> CreateMenuAsync(MenuDto menu)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Menus", menu);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<MenuDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Update an existing menu by sending a PUT request to the API
    public async Task<bool> UpdateMenuAsync(int menuId, MenuDto menu)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Menus/{menuId}", menu);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Delete a menu by sending a DELETE request to the API
    public async Task<bool> DeleteMenuAsync(int menuId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/Menus/{menuId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Create a menu-food item association by sending a POST request to the API
    public async Task<bool> CreateMenuFoodItemAsync(MenuFoodItemDto menuFoodItem)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/MenuFoodItems", menuFoodItem);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Delete a menu-food item association by sending a DELETE request to the API
    public async Task<bool> DeleteMenuFoodItemAsync(int menuId, int foodItemId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/MenuFoodItems/{menuId}/{foodItemId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Get all food items from the API
    public async Task<List<FoodItemDto>?> GetFoodItemsAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<FoodItemDto>>("api/FoodItems");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get a specific food item by ID from the API
    public async Task<FoodItemDto?> GetFoodItemAsync(int foodItemId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<FoodItemDto>($"api/FoodItems/{foodItemId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get all food bookings from the API
    public async Task<List<FoodBookingDto>?> GetFoodBookingsAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<List<FoodBookingDto>>("api/FoodBookings");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Get a specific food booking by ID from the API
    public async Task<FoodBookingDto?> GetFoodBookingAsync(int foodBookingId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<FoodBookingDto>($"api/FoodBookings/{foodBookingId}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Create a new food item by sending a POST request to the API
    public async Task<FoodItemDto?> CreateFoodItemAsync(FoodItemDto foodItem)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/FoodItems", foodItem);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<FoodItemDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Update an existing food item by sending a PUT request to the API
    public async Task<bool> UpdateFoodItemAsync(int foodItemId, FoodItemDto foodItem)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/FoodItems/{foodItemId}", foodItem);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Delete a food item by sending a DELETE request to the API
    public async Task<bool> DeleteFoodItemAsync(int foodItemId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/FoodItems/{foodItemId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    // Create a new food booking by sending a POST request to the API
    public async Task<FoodBookingDto?> CreateFoodBookingAsync(FoodBookingDto booking)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/FoodBookings", booking);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            return await response.Content.ReadFromJsonAsync<FoodBookingDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    // Update an existing food booking by sending a PUT request to the API
    public async Task<bool> DeleteFoodBookingAsync(int foodBookingId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/FoodBookings/{foodBookingId}");
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
