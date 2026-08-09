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
            var usersDto = new List<AdminUserListDto>();
            foreach(var user in users)
            {
                var dto = _mapper.Map<AdminUserListDto>(user);
                dto.Role = (await _userManager.GetRolesAsync(user)).ToList();
                usersDto.Add(dto);
            }

            return View(usersDto);
        }
    }
}
