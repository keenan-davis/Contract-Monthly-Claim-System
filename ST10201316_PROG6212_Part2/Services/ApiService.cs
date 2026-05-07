using ST10201316_PROG6212_Part2.Models;
using System.Text.Json;

namespace ST10201316_PROG6212_Part2.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<TblUser>> GetUserAsync()
        {
            var response = await _httpClient.GetAsync("/users");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TblUser>>();
        }
        public async Task<List<TblLecturer>> GetLecturerAsync()
        {
            var response = await _httpClient.GetAsync("/lecturers");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TblLecturer>>();
        }
        public async Task<List<TblCoordinator>> GetCoordinatorAsync()
        {
            var response = await _httpClient.GetAsync("/coordinators");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TblCoordinator>>();
        }
        public async Task<List<TblManager>> GetManagerAsync()
        {
            var response = await _httpClient.GetAsync("/coordinators");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TblManager>>();
        }
        public async Task<List<TblUser>> GetAdminAsync()
        {
            var response = await _httpClient.GetAsync("/admin");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<List<TblUser>>();
        }
        public async Task CreateUserAsync(TblUser newUser)
        {
            var response = await _httpClient.PostAsJsonAsync("/users", newUser);
            response.EnsureSuccessStatusCode();
        }

        public async Task CreateLecturerAsync(TblLecturer newLecturer)
        {
            var response = await _httpClient.PostAsJsonAsync("/lecturer", newLecturer);
            response.EnsureSuccessStatusCode();
        }
        public async Task CreateCoordinatorAsync(TblCoordinator newCoordinator)
        {
            var response = await _httpClient.PostAsJsonAsync("/coordinator", newCoordinator);
            response.EnsureSuccessStatusCode();
        }
        public async Task CreateManagerAsync(TblManager newManager)
        {
            var response = await _httpClient.PostAsJsonAsync("/manager", newManager);
            response.EnsureSuccessStatusCode();
        }
        public async Task CreateAdminAsync(TblUser newUser)
        {
            var response = await _httpClient.PostAsJsonAsync("/admin", newUser);
            response.EnsureSuccessStatusCode();
        }
        // Delete method for TblAvenger
        public async Task DeleteUserAsync(string username)
        {
            var response = await _httpClient.DeleteAsync($"/users/{username}");
            response.EnsureSuccessStatusCode();
        }
        // Method to log in a user
        public async Task<string> LoginAsync(LoginViewModel userLoginDto)
        {
            var response = await _httpClient.PostAsJsonAsync("/login", userLoginDto);

            // Ensure the response is successful
            response.EnsureSuccessStatusCode();

            // Read the response as a string
            var jsonString = await response.Content.ReadAsStringAsync();

            // Deserialize the response to a dictionary
            var result = JsonSerializer.Deserialize<Dictionary<string, string>>(jsonString);

            // Check if the token key exists (note the lowercase 'token')
            if (result != null && result.TryGetValue("token", out var token))
            {
                return token; // Return the token from the response
            }

            throw new Exception("Token not found in response"); // Throw an exception if the token is not found
        }
    }
}
