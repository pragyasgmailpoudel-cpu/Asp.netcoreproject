using DapperRepo.Models;
using DapperRepo.Repository.Infra;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Scripting;

namespace DapperRepo.Controllers
{
    public class AuthController(IAuthRepository _authRepository) : Controller
    {

        [HttpGet]
        public ActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _authRepository.GetLoginByUsername(model.Username);

            if (user is null || user.PasswordHash is null ||
                !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid Username or password");
                return View(model);
            }

            return RedirectToAction("Index", "Home");

        }


        [HttpGet]
        public ActionResult HashTest(string password)
        {
            return Content(BCrypt.Net.BCrypt.HashPassword(password));
        }


    }
}
