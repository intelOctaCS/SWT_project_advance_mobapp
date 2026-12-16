
using Supabase;
using Services;
namespace Repositories;
public class AuthenticationRepository
{
    
    private readonly HttpClient _httpClient;

    public AuthenticationRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<AuthenticationResponse?> LoginAsync(
        LoginRequest request)
    {
        // Send login request to backend API
        // Receive authentication response
        // Return the response
    }
}
