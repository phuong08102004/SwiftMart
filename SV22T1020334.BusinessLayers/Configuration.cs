using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SV22T1020334.BusinessLayers
{
    public static class Configuration
    {
        private static string _connectionString = "";
        /// <summary>
        /// Khởi tạo các cấu hình cho BusinessLayer
        /// (hàm này được gọi trước khi chạy ứng dụng)
        /// </summary>
        /// <param name="connectionString">Chuỗi kết nối đến SQL Server</param>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// Lấy chuỗi tham số kết nối đến CSDL
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}