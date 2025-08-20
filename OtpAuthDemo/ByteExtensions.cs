using OtpNet;

namespace OtpAuthDemo
{
    public static class ByteExtensions
    {
        public static string ToBase32(this byte[] bytes)
        {
            return Base32Encoding.ToString(bytes);
        }
    }
}
