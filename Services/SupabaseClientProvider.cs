using Supabase;

namespace Services;

public class SupabaseClientProvider
{
    private readonly string? _url;
    private readonly string? _key;

    private readonly SemaphoreSlim _lock = new(1, 1);

    private Task<Client>? _initializationTask;

    public SupabaseClientProvider()
    {
        _url = Environment.GetEnvironmentVariable("SUPABASE_URL");
        _key = Environment.GetEnvironmentVariable("SUPABASE_KEY");
    }

    public async Task<Client> GetClientAsync()
    {
        await _lock.WaitAsync();

        try
        {
            _initializationTask ??= InitializeAsync();

            return await _initializationTask;
        }
        catch
        {
            _initializationTask = null;
            throw;
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<Client> InitializeAsync()
    {
        var options = new SupabaseOptions
        {
            AutoRefreshToken = true
        };

        var client = new Client(_url, _key, options);

        await client.InitializeAsync();

        return client;
    }
}