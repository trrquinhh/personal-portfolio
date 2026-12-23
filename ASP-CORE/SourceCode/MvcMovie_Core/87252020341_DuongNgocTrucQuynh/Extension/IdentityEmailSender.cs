using Microsoft.AspNetCore.Identity.UI.Services;

namespace _87252020341_DuongNgocTrucQuynh.Extension;

public class IdentityEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public IdentityEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(
        string email,
        string subject,
        string htmlMessage)
    {
        var gmail = _configuration["Email:Address"];
        var password = _configuration["Email:AppPassword"];

        if (string.IsNullOrWhiteSpace(gmail) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Chưa cấu hình thông tin gửi email.");
        }

        var body = $@"
    <div style='font-family: Times New Roman, serif;
                font-size: 18px;
                line-height: 1.6;
                color: #222222;'>

        <h2 style='color: #801b35;
                   font-size: 26px;
                   margin-bottom: 20px;'>
            CINEVERSE
        </h2>

        {htmlMessage}

        <hr style='border: 0;
                   border-top: 1px solid #dddddd;' />

        <p>
            Trân trọng,<br />
            CINEVERSE
        </p>

        <p style='font-size: 15px; color: #777777;'>
            Đây là email tự động.
            Vui lòng không trả lời email này.
        </p>

    </div>";

        var success = await EmailServiceNew.SendMailGoogleSmtp(
            gmail,
            email,
            subject,
            body,
            gmail,
            password
        );

        if (!success)
        {
            throw new InvalidOperationException(
                "Không thể gửi email. Vui lòng thử lại sau.");
        }
    }
}