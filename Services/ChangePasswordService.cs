using System.Text.Json;
using Resend;
using ResendEmailMessage = Resend.EmailMessage;
using Repositories;
using Models;

namespace Services;

public class ChangePasswordService
{
    private readonly AccountRepository _accountRepository;
    private IResend? _resend;
    private string _fromEmail = string.Empty;

    public ChangePasswordService()
    {
        _accountRepository = new AccountRepository();
    }

    private async Task InitializeEmailSettingsAsync()
    {
        if (_resend != null)
        {
            return;
        }

        await using var stream = await FileSystem.OpenAppPackageFileAsync("appsettings.json");
        using var document = await JsonDocument.ParseAsync(stream);

        var resend = document.RootElement.GetProperty("Resend");
        var apiKey = resend.GetProperty("ApiKey").GetString();
        var domain = resend.GetProperty("Domain").GetString();

        _resend = ResendClient.Create(apiKey!);
        _fromEmail = $"SWT Project <noreply@{domain}>";
    }

    public async Task<bool> SendVerificationCodeAsync(string email, string code)
    {
        var account = await _accountRepository.GetAccountByEmailAsync(email);
        if (account == null)
        {
            return false;
        }

        await InitializeEmailSettingsAsync();

        var message = new ResendEmailMessage
        {
            From = _fromEmail,
            To = { email },
            Subject = "Password Reset Verification Code",
            HtmlBody = $"<p>Your verification code is <strong>{code}</strong>.</p>"
        };

        await _resend!.EmailSendAsync(message);

        return true;
    }

    public async Task<bool> ChangePasswordAsync(string email, string newPassword)
    {
        var account = await _accountRepository.GetAccountByEmailAsync(email);
        if (account == null)
        {
            return false;
        }

        var passwordHash = await Task.Run(() => PasswordHasher.Hash(newPassword));
        await _accountRepository.ChangePasswordAsync(account.Id, passwordHash);

        return true;
    }
}
