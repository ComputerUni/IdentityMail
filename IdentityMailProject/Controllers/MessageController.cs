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

        public IActionResult SendMail()
        {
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
            };

            _context.UserMessages.Add(newMessage);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        public IActionResult DraftMail()
        {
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
            draft.ReceiverId = receiver.Id;
            draft.SendDate = DateTime.Now;
            draft.IsDraft = true;
            _context.UserMessages.Add(draft);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> DraftMailUpdate(int id)
        {
            var draft = await _context.UserMessages.Include(x => x.Receiver).FirstOrDefaultAsync(x => x.Id == id);
            if(draft == null)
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
            if(receiver is null)
            {
                ModelState.AddModelError("", "Girdiğiniz mail ile sistemde kayıtlı bir kullanıcı bulunamadı");
                return View(draftMailDto);
            }

            draft.Subject = draftMailDto.Subject;
            draft.Body = draftMailDto.Body;
            draft.ReceiverId = receiver.Id;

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
            return RedirectToAction("ReceiveMailList");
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

        [HttpGet]
        public async Task<IActionResult> ImportantMail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportantMail(int id)
        {
            var message = await _context.UserMessages.FindAsync(id);
            if (message == null) return NotFound();

            message.IsImportant = !message.IsImportant;
            _context.UserMessages.Update(message);
            await _context.SaveChangesAsync();

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("MailList");
        }
    }
}
