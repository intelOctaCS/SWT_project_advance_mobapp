using Supabase;
using System.Text.Json;
using Microsoft.Maui.Storage;
namespace Services;

public class SupabaseClientProvider
{
    //in anion diay aron single instance rajud 
    private static readonly Lazy<SupabaseClientProvider> _instance = new(() => new SupabaseClientProvider());
        
    private readonly SemaphoreSlim _lock = new(1, 1);

    private Task<Client>? _initializationTask;
    public static SupabaseClientProvider Instance => _instance.Value;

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

    public async Task<Client> InitializeAsync()
    {
        await using var stream = await FileSystem.OpenAppPackageFileAsync("appsettings.json"); //open 

        using var document = await JsonDocument.ParseAsync(stream); //read json


        var supabase = document.RootElement.GetProperty("Supabase"); //

        var url = supabase.GetProperty("Url").GetString();
        var key = supabase.GetProperty("AnonKey").GetString();

        var options = new SupabaseOptions
        {
            AutoRefreshToken = true
        };

        var client = new Client(url, key, options);

        await client.InitializeAsync();

        return client;
    }
}