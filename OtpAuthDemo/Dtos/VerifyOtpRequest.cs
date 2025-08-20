namespace OtpAuthDemo.Dtos
{
    public class VerifyOtpRequest
    {
        public Guid UserId { get; set; }
        public string Code { get; set; }
    }
}
