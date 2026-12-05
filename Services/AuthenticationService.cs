namespace Services;
using Repositories;
using Models;
public class AuthenticationService
{
   
    private AccountRepository _accountRepository;

    public AuthenticationService()
    {
        _accountRepository = new AccountRepository();
    }

    //SIGN UP
    public async Task<AccountModel?> SignUpAsync(AccountModel newAccount)
    {
       var username = newAccount.Username.Trim();

       var existingAccount = await _accountRepository.GetAccountByUsernameAsync(username);

        if (existingAccount != null)
        {
            throw new Exception("Username already exists.");
        }

        return await _accountRepository.AddAccountAsync(newAccount);
    }

    //LOGIN
    public async Task<AccountModel?> LoginAsync(string username, string password)
    {
        // throw error if email and password is empty

        username = username.Trim();

        var account = await _accountRepository.GetAccountByUsernameAsync(username);

        if (account == null || account.Password != password)
        {
           return null;
        }

        return account;
        
    }

   
}