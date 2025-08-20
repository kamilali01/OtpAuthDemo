namespace OtpAuthDemo.Dtos
{
    public class AuthResponse
    {
        public Guid UserId { get; set; }
        public string Username { get; set; }
        public string? QrCodeBase64 { get; set; }
        public bool OtpEnabled { get; set; }
    }
}
