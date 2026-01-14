using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Simulasiyag3.Models;
using Simulasiyag3.ViewModels.RegisterViewModels;

namespace Simulasiyag3.Controllers
{
    public class AccountController(UserManager<AppUser> _userManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            AppUser user = new()
            {
                Email = vm.EmailAddress,
                FullName = vm.FullName,
                UserName = vm.UserName 
                
            };
            var result = await _userManager.CreateAsync(user, vm.Password);

            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }

            return RedirectToAction("Index", "Home");
            
        }
        public IActionResult Login()
        {
            return View();
        }
    }
}
