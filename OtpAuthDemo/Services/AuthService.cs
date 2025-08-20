using OtpNet;
using QRCoder;
using System.Collections.Concurrent;

namespace OtpAuthDemo.Services
{
    public class AuthService
    {
        private readonly ConcurrentDictionary<string, string> _userSecrets = new();

        public string GenerateQrCode(string email)
        {
            var secret = KeyGeneration.GenerateRandomKey(20);
            var base32Secret = Base32Encoding.ToString(secret);

            _userSecrets[email] = base32Secret;

            var otpUri = $"otpauth://totp/DemoApp:{email}?secret={base32Secret}&issuer=DemoApp";
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(otpUri, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new Base64QRCode(qrCodeData);

            return qrCode.GetGraphic(20);
        }

        public bool VerifyCode(string email, string code)
        {
            if (!_userSecrets.TryGetValue(email, out var secret)) return false;

            var totp = new Totp(Base32Encoding.ToBytes(secret));
            return totp.VerifyTotp(code, out _);
        }
    }
}
