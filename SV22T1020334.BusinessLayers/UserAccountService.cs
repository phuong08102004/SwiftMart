using SV22T1020334.DataLayers.Interfaces;
using SV22T1020334.DataLayers.SQLSever; // Lưu ý check lại chính xác tên namespace này
using SV22T1020334.Models.Security;

namespace SV22T1020334.BusinessLayers
{
    public static class UserAccountService
    {
        private static readonly IUserAccountRepository customerAccountDB;

        static UserAccountService()
        {
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        public static async Task<UserAccount?> AuthorizeAsync(string userName, string password)
        {
            return await customerAccountDB.AuthorizeAsync(userName, password);
        }

        public static async Task<bool> ChangePasswordAsync(string userName, string password)
        {
            return await customerAccountDB.ChangePasswordAsync(userName, password);
        }
    }
}