namespace MYAcademy_IdentityEmailProject.Helpers;

public static class EmailTemplates
{
    private const string BrandName = "VeloMail";

    private static string WrapLayout(string title, string contentHtml)
    {
        return $@"
<!DOCTYPE html>
<html lang=""tr"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>{title}</title>
</head>
<body style=""margin:0; padding:0; background-color:#f8fafa; font-family:'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif; color:#1f2937; -webkit-font-smoothing:antialiased;"">
    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""background-color:#f8fafa; padding:40px 16px;"">
        <tr>
            <td align=""center"">
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width:460px; background-color:#ffffff; border:1px solid #e2e8e8; border-radius:8px; overflow:hidden;"">
                    <!-- Üst Marka Satırı -->
                    <tr>
                        <td style=""padding:24px 32px 20px; border-bottom:1px solid #edf1f1;"">
                            <span style=""display:inline-block; width:8px; height:8px; background-color:#0d9488; border-radius:50%; margin-right:8px; vertical-align:middle;""></span>
                            <span style=""font-size:16px; font-weight:700; color:#263238; letter-spacing:-0.02em; vertical-align:middle;"">{BrandName}</span>
                        </td>
                    </tr>
                    <!-- İçerik -->
                    <tr>
                        <td style=""padding:28px 32px;"">
                            {contentHtml}
                        </td>
                    </tr>
                    <!-- Alt Bilgi -->
                    <tr>
                        <td style=""padding:16px 32px; background-color:#f8fafa; border-top:1px solid #edf1f1; font-size:12px; line-height:1.5; color:#64748b;"">
                            Bu işlemi siz başlatmadıysanız bu e-postayı güvenle dikkate almayabilirsiniz.
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";
    }

    public static string VerificationCode(string fullName, int code)
    {
        var body = $@"
                <h1 style=""margin:0 0 12px; font-size:18px; font-weight:700; color:#1f2937;"">E-posta Doğrulama</h1>
                <p style=""margin:0 0 20px; font-size:14px; line-height:1.6; color:#374151;"">
                    Merhaba <strong>{fullName}</strong>, kurumsal hesabınızı etkinleştirmek için aşağıdaki 6 haneli doğrulama kodunu kullanın.
                </p>
                <div style=""margin:0 0 20px; padding:16px; background-color:#f0fdfa; border:1px solid #ccfbf1; border-radius:8px; text-align:center;"">
                    <span style=""font-size:26px; font-weight:700; letter-spacing:6px; color:#0f766e; font-variant-numeric:tabular-nums;"">{code}</span>
                </div>
                <p style=""margin:0; font-size:13px; line-height:1.5; color:#64748b;"">
                    Güvenliğiniz için bu kod <strong>3 dakika</strong> boyunca geçerlidir.
                </p>";

        return WrapLayout("Doğrulama Kodu", body);
    }

    public static string ResetPassword(string fullName, string resetUrl)
    {
        var body = $@"
                <h1 style=""margin:0 0 12px; font-size:18px; font-weight:700; color:#1f2937;"">Şifre Sıfırlama Talebi</h1>
                <p style=""margin:0 0 22px; font-size:14px; line-height:1.6; color:#374151;"">
                    Merhaba <strong>{fullName}</strong>, hesabınız için bir şifre sıfırlama talebi aldık. Yeni şifrenizi belirlemek için aşağıdaki butona tıklayın.
                </p>
                <div style=""margin:0 0 22px;"">
                    <a href=""{resetUrl}"" target=""_blank"" style=""display:inline-block; padding:12px 24px; background-color:#0d9488; color:#ffffff; font-size:14px; font-weight:600; text-decoration:none; border-radius:8px;"">
                        Şifremi Sıfırla
                    </a>
                </div>
                <p style=""margin:0; font-size:12px; line-height:1.5; color:#64748b; word-break:break-all;"">
                    Buton çalışmazsa bağlantıyı tarayıcınıza yapıştırın:<br>
                    <a href=""{resetUrl}"" style=""color:#0f766e; text-decoration:underline;"">{resetUrl}</a>
                </p>";

        return WrapLayout("Şifre Sıfırlama", body);
    }
}