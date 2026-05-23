using SV22T1020334.Models.HR;
using System.Collections.Generic;

namespace SV22T1020334.Admin.Models
{
    /// <summary>
    /// ViewModel dùng cho chức năng quản lý và phân quyền nhân viên
    /// </summary>
    public class EmployeeRoleViewModel
    {
        /// <summary>
        /// Thông tin nhân viên
        /// </summary>
        public Employee Employee { get; set; } = new Employee();

        /// <summary>
        /// Danh sách các quyền (Role) đã được chọn cho nhân viên
        /// </summary>
        public List<string> SelectedRoles { get; set; } = new List<string>();
    }
}