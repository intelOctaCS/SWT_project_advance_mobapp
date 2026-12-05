
using Supabase;
using Services;
using Models;
namespace Repositories;

//tas ang purpose ani bai kay userprofileee... so for the meantime pwede ra dili sa tani gamiton kay.. login2 raman ta
public class AccountRepository
{
    private readonly SupabaseClientProvider _supabaseClientProvider;
    public AccountRepository()
    {
        _supabaseClientProvider = SupabaseClientProvider.Instance;
    }

    //CRUD functions

    //Pasabot ani.. is mag create siya new row sa supabase 
    public async Task<AccountModel?> AddAccountAsync(AccountModel account)
    {
        var client = await _supabaseClientProvider.GetClientAsync();
        var response = await client.From<AccountModel>().Insert(account);

        return response.Models.FirstOrDefault();
    }

    public async Task<AccountModel?> GetAccountByUsernameAsync(string username)
    {
        var client = await _supabaseClientProvider.GetClientAsync();
        var response = await client.From<AccountModel>().Where(acc => acc.Username == username).Get();

        return response.Models.FirstOrDefault();
    }
    

    

}