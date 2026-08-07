using AutoMapper;
using IdentityMailProject.DTOs.UserProfileDtos;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.Controllers
{
    [Authorize]
    public class ProfileController(UserManager<AppUser> _userManager, IMapper _mapper, SignInManager<AppUser> _signInManager, IWebHostEnvironment _env) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user == null) return NotFound();

            var model = _mapper.Map<UserProfileDto>(user);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserProfileDto userProfileDto)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);

            if (user == null) return NotFound();

            _mapper.Map(userProfileDto, user);

            var usernameResult = await _userManager.SetUserNameAsync(user, userProfileDto.UserName);
            if (!usernameResult.Succeeded)
            {
                foreach (var error in usernameResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(userProfileDto);
            }

            if (!string.IsNullOrEmpty(userProfileDto.NewPassword))
            {
                if (userProfileDto.NewPassword != userProfileDto.ConfirmPassword)
                {
                    ModelState.AddModelError("", "Şifreler birbirleriyle eşleşmiyor.");
                    return View(userProfileDto);
                }

                var removeResult = await _userManager.RemovePasswordAsync(user);

                if (!removeResult.Succeeded)
                {
                    foreach (var error in removeResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(userProfileDto);
                }

                var addResult = await _userManager.AddPasswordAsync(user, userProfileDto.NewPassword);

                if (!addResult.Succeeded)
                {
                    foreach (var error in addResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(userProfileDto);
                }
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(userProfileDto);
            }

            await _signInManager.RefreshSignInAsync(user);

            return RedirectToAction("Index");
        }


        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return null;
            var path = Path.Combine(_env.WebRootPath, "uploads", "avatar");
            Directory.CreateDirectory(path);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            using var stream = System.IO.File.Create(Path.Combine(path, fileName));
            await file.CopyToAsync(stream);

            return "/uploads/avatar/" + fileName;
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfileImage(IFormFile? ImageFile)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            if (user == null) return NotFound();

            var imagePath = await SaveImageAsync(ImageFile);

            if (imagePath != null)
            {
                if (!string.IsNullOrEmpty(user.ProfileImageUrl))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, user.ProfileImageUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }


                }
                user.ProfileImageUrl = imagePath;
            }

            await _userManager.UpdateAsync(user);
            return RedirectToAction("Index");
        }
    }
}
