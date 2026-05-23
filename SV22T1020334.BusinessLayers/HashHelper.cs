using System.Security.Cryptography;
using System.Text;

namespace SV22T1020334.BusinessLayers
{
    /// <summary>
    /// Hỗ trợ các chức năng mã hóa dữ liệu
    /// </summary>
    public static class HashHelper
    {
        /// <summary>
        /// Mã hóa chuỗi văn bản sang định dạng MD5
        /// </summary>
        public static string HashMD5(string input)
        {
            if (input == null) return "";
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            var sb = new StringBuilder(hashBytes.Length * 2);
            foreach (var b in hashBytes)
                sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}