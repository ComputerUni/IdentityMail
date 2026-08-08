using AutoMapper;
using IdentityMailProject.DTOs.AdminDtos;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutUsersViewComponent(UserManager<AppUser> _userManager, IMapper _mapper) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var users = await _userManager.Users.ToListAsync();
            var usersDto = _mapper.Map<List<AdminUserListDto>>(users);
            return View(usersDto);
        }
    }
}
