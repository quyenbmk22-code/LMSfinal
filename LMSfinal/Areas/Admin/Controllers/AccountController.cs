using LMSfinal.Data;
using LMSfinal.Models;
using LMSfinal.Models.DTOs;
using LMSfinal.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LMSfinal.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private UserManager<ApplicationUser> _userManager;
        private SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _DataContext;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager, ApplicationDbContext _Context, RoleManager<IdentityRole> roleManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _DataContext = _Context;
            _roleManager = roleManager;
        }
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();

            var result = new List<UserWithRoleVM>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                result.Add(new UserWithRoleVM
                {
                    User = user,
                    Roles = roles
                });
            }

            return View(result);
        }

        // danh cho giang vien
        [HttpGet]
        public async Task<IActionResult> CreateAccount()
        {
            var role = await _roleManager.Roles.OrderByDescending(x => x.Id).ToListAsync();
            ViewBag.Roles = new SelectList(role, "Id", "Name");
            return View();
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAccount(AccountVM user)
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            if (ModelState.IsValid)
            {
                ApplicationUser newUser = new ApplicationUser { UserName = user.UserName, Email = user.Email , FullName = user.FullName};
                IdentityResult result = await _userManager.CreateAsync(newUser, user.Password);
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(user.RoleId))
                    {
                        // 🔥 TÌM ROLE THEO ID
                        var role = await _roleManager.FindByIdAsync(user.RoleId);

                        if (role != null)
                        {
                            await _userManager.AddToRoleAsync(newUser, role.Name);
                        }
                    }

                    return RedirectToAction("index", "Account", new { area = "Admin" });
                }
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(user);
        }
    }
}
