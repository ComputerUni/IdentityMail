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
    public class DraftMailController(AppDbContext _context, UserManager<AppUser> _userManager, IMapper _mapper) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> DraftMail()
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.categories = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).ToListAsync();
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> DraftMail(DraftMailDto draftMailDto)
        {
            var sender = await _userManager.FindByNameAsync(User.Identity.Name);
            var receiver = await _userManager.FindByEmailAsync(draftMailDto.ReceiverMail);

            if (receiver is null)
            {
                ModelState.AddModelError("", "Girdiğiniz mail ile sistemde kayıtlı bir kullanıcı bulunamadı");
                return View(draftMailDto);
            }

            var draft = _mapper.Map<UserMessage>(draftMailDto);
            draft.SenderId = sender.Id;
            draft.ReceiverId = receiver?.Id ?? 0;
            draft.SendDate = DateTime.Now;
            draft.IsDraft = true;
            _context.UserMessages.Add(draft);
            await _context.SaveChangesAsync();

            return RedirectToAction("DraftMail", "DraftMail");
        }

        [HttpGet]
        public async Task<IActionResult> DraftMailUpdate(int id)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            ViewBag.categories = await _context.Categories.Where(x => x.UserId == user.Id.ToString()).ToListAsync();
            var draft = await _context.UserMessages.Include(x => x.Receiver).FirstOrDefaultAsync(x => x.Id == id);
            if (draft == null)
            {
                return NotFound();
            }
            var dto = _mapper.Map<DraftMailDto>(draft);
            dto.ReceiverMail = draft.Receiver.Email;

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> DraftMailUpdate(int id, DraftMailDto draftMailDto)
        {
            var draft = await _context.UserMessages.FindAsync(id);
            if (draft == null)
            {
                return NotFound();
            }
            var receiver = await _userManager.FindByEmailAsync(draftMailDto.ReceiverMail);
            if (receiver is null)
            {
                ModelState.AddModelError("", "Girdiğiniz mail ile sistemde kayıtlı bir kullanıcı bulunamadı");
                return View(draftMailDto);
            }

            draft.Subject = draftMailDto.Subject;
            draft.Body = draftMailDto.Body;
            draft.ReceiverId = receiver.Id;
            draft.CategoryId = draftMailDto.CategoryId;

            draft.SendDate = DateTime.Now;
            draft.IsDraft = true;

            _context.UserMessages.Update(draft);
            await _context.SaveChangesAsync();

            return RedirectToAction("DraftMail");

        }

        [HttpPost]
        public async Task<IActionResult> SendDraft(int id)
        {
            var message = await _context.UserMessages.Include(x => x.Sender).FirstOrDefaultAsync(x => x.Id == id);
            if (message is null)
                return RedirectToAction("Index");
            message.IsDraft = false;
            message.IsRead = false;
            message.SendDate = DateTime.Now;
            _context.UserMessages.Update(message);
            await _context.SaveChangesAsync();
            return RedirectToAction("ReceiveMailList", "Message");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteDraft(int id)
        {
            var message = await _context.UserMessages.FindAsync(id);
            if (message is null)
                return RedirectToAction("Index");

            _context.UserMessages.Remove(message);
            await _context.SaveChangesAsync();
            return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
