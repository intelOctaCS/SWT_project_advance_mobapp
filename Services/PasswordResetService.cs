using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Repositories;
using Models;

namespace Services;

public class SmtpEmailException : Exception
{
    public SmtpEmailException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}

public class PasswordResetService
{
    // Must match tools/generate_gmail_config.py
    private const string ConfigPassphrase = "SWTProject-GmailSmtp-Key-v1";
    private const string ConfigSalt = "SWT-Gmail-Salt-v1";
    private const int ConfigIterations = 100000;
    private const string SmtpHost = "smtp.gmail.com";
    private const int SmtpPort = 587;
    private const int SmtpTimeoutMilliseconds = 20000;
    private const string SenderName = "SWT Project";

    private readonly AccountRepository _accountRepository;
    private string _gmailUser = string.Empty;
    private string _gmailAppPassword = string.Empty;
    private bool _isSmtpSettingsLoaded;

    public PasswordResetService()
    {
        _accountRepository = new AccountRepository();
    }

    private async Task InitializeSmtpSettingsAsync()
    {
        if (_isSmtpSettingsLoaded)
        {
            return;
        }

        await using var stream = await FileSystem.OpenAppPackageFileAsync("gmailsettings.json");
        using var document = await JsonDocument.ParseAsync(stream);

        var gmail = document.RootElement;
        var encryptedUser = gmail.GetProperty("User").GetString()!;
        var encryptedAppPassword = gmail.GetProperty("AppPassword").GetString()!;

        _gmailUser = DecryptValue(encryptedUser);
        _gmailAppPassword = DecryptValue(encryptedAppPassword);
        _isSmtpSettingsLoaded = true;
    }

    private static string DecryptValue(string encryptedBase64)
    {
        var payload = Convert.FromBase64String(encryptedBase64);
        var iv = payload[..16];
        var ciphertext = payload[16..];

        var key = Rfc2898DeriveBytes.Pbkdf2(
            ConfigPassphrase,
            System.Text.Encoding.UTF8.GetBytes(ConfigSalt),
            ConfigIterations,
            HashAlgorithmName.SHA256,
            32);

        using var aes = Aes.Create();
        aes.Key = key;
        aes.IV = iv;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        var plainBytes = decryptor.TransformFinalBlock(ciphertext, 0, ciphertext.Length);
        return System.Text.Encoding.UTF8.GetString(plainBytes);
    }

    public async Task<bool> SendVerificationCodeAsync(string email, string code)
    {
        var account = await _accountRepository.GetAccountByEmailAsync(email);
        if (account == null)
        {
            return false;
        }

        await InitializeSmtpSettingsAsync();

        try
        {
            using var message = new MailMessage
            {
                From = new MailAddress(_gmailUser, SenderName),
                Subject = "Password Reset Verification Code",
                Body = $"<p>Your verification code is <strong>{code}</strong>.</p>",
                IsBodyHtml = true
            };
            message.To.Add(email);

            using var client = new SmtpClient(SmtpHost, SmtpPort)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_gmailUser, _gmailAppPassword),
                Timeout = SmtpTimeoutMilliseconds
            };

            await client.SendMailAsync(message);
            return true;
        }
        catch (SmtpException ex)
        {
            throw MapSmtpException(ex);
        }
        catch (TimeoutException ex)
        {
            throw new SmtpEmailException("Connection timed out. Please check your internet and try again.", ex);
        }
        catch (SocketException ex)
        {
            throw new SmtpEmailException("Could not connect to the email server. Please check your internet and try again.", ex);
        }
        catch (IOException ex)
        {
            throw new SmtpEmailException("Could not connect to the email server. Please check your internet and try again.", ex);
        }
    }

    private static SmtpEmailException MapSmtpException(SmtpException ex)
    {
        var details = (ex.InnerException?.Message ?? string.Empty) + " " + ex.Message;

        if (ex.StatusCode == SmtpStatusCode.ClientNotPermitted ||
            details.Contains("535") || details.Contains("5.7.8"))
        {
            return new SmtpEmailException("Email login failed. The Gmail username or app password is incorrect.", ex);
        }

        if (details.Contains("534") || details.Contains("5.7.9"))
        {
            return new SmtpEmailException("Gmail rejected the login. Please use a Gmail App Password.", ex);
        }

        if (ex.StatusCode == SmtpStatusCode.GeneralFailure &&
            (details.Contains("timed out", StringComparison.OrdinalIgnoreCase) ||
             details.Contains("timeout", StringComparison.OrdinalIgnoreCase)))
        {
            return new SmtpEmailException("Connection timed out. Please check your internet and try again.", ex);
        }

        return new SmtpEmailException("Failed to send the email. Please try again.", ex);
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
