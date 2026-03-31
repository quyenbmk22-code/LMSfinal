using LMSfinal.Models.EF;
using Microsoft.AspNetCore.Identity;

namespace LMSfinal.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public string? Avatar { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Quan hệ: Một người dùng có thể đăng ký nhiều khóa học
        public List<Enrollment> Enrollments { get; set; } = new();

    }
}
