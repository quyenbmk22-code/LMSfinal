using System.ComponentModel.DataAnnotations;

namespace LMSfinal.Models.ViewModels
{
    public class AccountVM
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Tên tài khoản")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Tên đầy đủ")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "hãy nhập email"), EmailAddress]
        public string Email { get; set; }
        [DataType(DataType.Password), Required(ErrorMessage = " hãy nhập đúng yêu cầu mật khẩu")]
        public string Password { get; set; }

        public string RoleId { get; set; }
    }
}
