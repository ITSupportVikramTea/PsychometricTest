using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using PsychoTest.Models;

namespace PsychoTest.Data
{
    public static class Auth
    {
        public static readonly PasswordHasher<AppUser> H = new();
        public static Task SignIn(HttpContext c, AppUser u)
        {
            var id = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Name, u.Name), new Claim(ClaimTypes.Role, u.Role) },
                CookieAuthenticationDefaults.AuthenticationScheme);
            return c.SignInAsync(new ClaimsPrincipal(id));
        }
        public static int Uid(this ClaimsPrincipal p) => int.Parse(p.FindFirstValue(ClaimTypes.NameIdentifier)!);
        public static string Sha(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
        public static string NewOtp() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
             
        // Returns false when SMTP is not configured
        public static async Task<bool> Mail(IConfiguration cfg, string to, string subject, string body)
        {
            var s = cfg.GetSection("Smtp");
            if (string.IsNullOrWhiteSpace(s["Host"])) return false;
            using var cl = new SmtpClient(s["Host"], s.GetValue("Port", 587)) { EnableSsl = s.GetValue("Ssl", true), Credentials = new NetworkCredential(s["User"], s["Password"]) };
            await cl.SendMailAsync(new MailMessage(s["From"]!, to, subject, body));
            return true;
        }
    }
}
