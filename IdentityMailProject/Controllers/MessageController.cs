using AutoMapper;
using IdentityMailProject.Context;
using IdentityMailProject.DTOs.UserMessageDtos;
using IdentityMailProject.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityMailProject.Controllers
{
    [Authorize]
    public class MessageController(UserManager<AppUser> _userManager, AppDbContext _context, IMapper _mapper) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;
            var messages = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> MailList()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.fullName = user.FirstName + " " + user.LastName;
            var messages = await _context.UserMessages.Include(x => x.Sender).Where(x => x.ReceiverId == user.Id && x.IsDraft == false).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> ReceiveMailList()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            var messages = await _context.UserMessages.Include(x => x.Receiver).Where(x => x.SenderId == user.Id && x.IsDraft == false).OrderByDescending(x => x.SendDate).ToListAsync();
            return View(messages);
        }

        public async Task<IActionResult> SendMail()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.categories = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendMail(SendMailDto sendMailDto)
        {
            var sender = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiver = await _userManager.FindByEmailAsync(sendMailDto.ReceiverMail);

            if (receiver is null)
            {
                ModelState.AddModelError(string.Empty, "Girdiğiniz mail ile sistemde kayıtlı bir kullanıcı bulunamadı");
                return View(sendMailDto);
            }

            var newMessage = new UserMessage
            {
                SendDate = DateTime.Now,
                ReceiverId = receiver.Id,
                SenderId = sender.Id,
                Subject = sendMailDto.Subject,
                Body = sendMailDto.Body,
                CategoryId = sendMailDto.CategoryId,
            };

            _context.UserMessages.Add(newMessage);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> MailDetail(int id)
        {
            var message = await _context.UserMessages.Include(x => x.Sender).FirstOrDefaultAsync(x => x.Id == id);

            if (message is null)
                return RedirectToAction("Index");

            message.IsRead = true;
            await _context.SaveChangesAsync();

            return View(message);
        }
    }
}
