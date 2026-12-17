namespace Services;
using System.Security.Cryptography;
using System.Text;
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
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(newAccount.Password))
        {
            throw new Exception("Username and password are required.");
        }

        var existingAccountByUsername = await _accountRepository.GetAccountByUsernameAsync(username);
        if (existingAccountByUsername != null)
        {
            throw new Exception($"user '{username}' already exists.");
        }
        if(newAccount.Email!=null)
        {
            var email = newAccount.Email.Trim();
            var existingAccountByEmail = await _accountRepository.GetAccountByEmailAsync(email);
            if(existingAccountByEmail != null)
            {
                throw new Exception("Email already used");
            }
        }

        // save the trimmed username, and ONLY the hash of the password (never the real one)
        newAccount.Username = username;
        var plainPassword = newAccount.Password;
        newAccount.Password = await Task.Run(() => PasswordHasher.Hash(plainPassword)); // slow on purpose, keep off UI thread

        return await _accountRepository.AddAccountAsync(newAccount);
    }

    //LOGIN
    // Accepts an email address or a username. Old accounts can still log in by username.
    public async Task<AccountModel?> LoginAsync(string identifier, string password)
    {
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        identifier = identifier.Trim();

        var account = identifier.Contains('@')
            ? await _accountRepository.GetAccountByEmailAsync(identifier)
            : await _accountRepository.GetAccountByUsernameAsync(identifier);

        if (account == null)
        {
            return null;
        }

        if (PasswordHasher.IsHashed(account.Password))
        {
            // normal case: compare against the hash
            var ok = await Task.Run(() => PasswordHasher.Verify(password, account.Password));
            return ok ? account : null;
        }

        // LEGACY: account created before hashing existed (plain-text in DB).
        // Accept it once, then immediately replace it with a hash.
        var matches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(account.Password),
            Encoding.UTF8.GetBytes(password));

        if (!matches)
        {
            return null;
        }

        try
        {
            var newHash = await Task.Run(() => PasswordHasher.Hash(password));
            await _accountRepository.UpdatePasswordAsync(account.Id, newHash);
            account.Password = newHash;
        }
        catch (Exception ex)
        {
            // login still succeeds; the upgrade will be retried next login
            System.Diagnostics.Debug.WriteLine($"Password upgrade failed: {ex.Message}");
        }

        return account;
    }


}