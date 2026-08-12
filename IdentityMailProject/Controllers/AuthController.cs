using IdentityMailProject.DTOs.AuthDtos;
using IdentityMailProject.DTOs.UserDtos;
using IdentityMailProject.Entities;
using IdentityMailProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace IdentityMailProject.Controllers
{
    public class AuthController(UserManager<AppUser> _userManager, SignInManager<AppUser> _signInManager, IMailService _mailService) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if(registerDto.Password != registerDto.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Şifreler birbiriyle uyumlu değil.");
                return View();
            }

            var user = new AppUser
            {
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                UserName = registerDto.UserName
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if(!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }

                return View(registerDto);
            }

            await _userManager.AddToRoleAsync(user, "User");

            var token = Guid.NewGuid().ToString();
            user.EmailConfirmToken = token;
            await _userManager.UpdateAsync(user);

            var link = Url.Action("ConfirmEmail", "Auth", new { token = token, email = user.Email }, Request.Scheme);

            await _mailService.SendEmailConfirmationAsync(user.Email, link);

            return RedirectToAction("Login");

        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if(user == null)
            {
                ModelState.AddModelError(string.Empty, "Bu mail sistemde kayıtlı değil");
                return View(loginDto);
            }

            if(user != null && await _userManager.IsLockedOutAsync(user))
            {
                return RedirectToAction("AccountLocked", "Auth");
            }

            if(!user.IsEmailConfirmed)
            {
                ModelState.AddModelError(string.Empty, "Lütfen e-posta adresinizi doğrulayın.");
                return View(loginDto);
            }


            var result = await _signInManager.PasswordSignInAsync(user, loginDto.Password, false, false);

            if(!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Email veya şifre hatalı");
                return View(loginDto);
            }

            if(await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Message");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string token, string email)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByEmailAsync(email);

            if(user == null || user.EmailConfirmToken != token)
            {
                TempData["Message"] = "Geçersiz veya süresi dolmuş doğrulama bağlantısı";
                return View("ConfirmEmailError");
            }

            user.IsEmailConfirmed = true;
            user.EmailConfirmToken = null;
            await _userManager.UpdateAsync(user);

            return View();
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if(user == null)
            {
                ModelState.AddModelError(string.Empty, "Bu mail sistemde kayıtlı değil");
                return View();
            }

            var token = Guid.NewGuid().ToString();
            user.PasswordResetToken = token;
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
            await _userManager.UpdateAsync(user);

            var link = Url.Action("ResetPassword", "Auth", new { token = token, email = user.Email }, Request.Scheme);
            await _mailService.SendPasswordResetAsync(user.Email, link);

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            var model = new ResetPasswordDto { Token = token, Email = email };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            var user = await _userManager.FindByEmailAsync(resetPasswordDto.Email);

            if(user == null || user.PasswordResetToken != resetPasswordDto.Token)
            {
                ModelState.AddModelError(string.Empty, "Geçersiz işlem");
                return View(resetPasswordDto);
            }

            if(user.PasswordResetTokenExpiry < DateTime.UtcNow)
            {
                ModelState.AddModelError(string.Empty, "Link süresi dolmuş");
                return View(resetPasswordDto);
            }

            if(resetPasswordDto.NewPassword != resetPasswordDto.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Şifreler birbiriyle uyumlu değil");
                return View(resetPasswordDto);
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);

            if(!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View(resetPasswordDto);
            }

            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;
            await _userManager.UpdateAsync(user);

            return RedirectToAction("Login");
        }


        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult AccountLocked()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        

    }
}
