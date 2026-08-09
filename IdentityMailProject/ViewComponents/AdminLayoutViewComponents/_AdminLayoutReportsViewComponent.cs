using AutoMapper;
using IdentityMailProject.Context;
using IdentityMailProject.DTOs.AdminDtos;
using IdentityMailProject.Entities;
using IdentityMailProject.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace IdentityMailProject.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutReportsViewComponent(AppDbContext _context) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var reports = await _context.Reports.Include(x => x.Message).ThenInclude(r => r.Sender).Include(r => r.ReportedByUser).ToListAsync();

            var dto = reports.Select(r => new AdminReportListDto
            {
                Id = r.Id,
                Reason = r.Reason,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                MessageSubject = r.Message.Subject,
                MessageBody = r.Message.Body,
                SenderName = r.Message.Sender.FirstName + " " + r.Message.Sender.LastName,
                ReporterName = r.ReportedByUser.FirstName + " " + r.ReportedByUser.LastName,
                ReporterProfileImage = r.ReportedByUser.ProfileImageUrl,
                ReporterEmail = r.ReportedByUser.Email,
                MessageId = r.MessageId,
                MessageSendDate = r.Message.SendDate
            }).ToList();

            var statusFilter = HttpContext.Request.Query["status"].ToString();

            DateTime? startDate = DateTime.TryParse(HttpContext.Request.Query["startDate"], out DateTime sDate) ? sDate : null;

            DateTime? endDate = DateTime.TryParse(HttpContext.Request.Query["endDate"], out DateTime eDate) ? eDate : null;

            var page = int.TryParse(HttpContext.Request.Query["page"], out int p) ? p : 1;

            if (!string.IsNullOrEmpty(statusFilter) && Enum.TryParse<ReportStatus>(statusFilter, out var status))
            {
                dto = dto.Where(x => x.Status == status).ToList();
            }

            if (startDate.HasValue)
            {
                dto = dto.Where(x => x.CreatedAt >= startDate).ToList();
            }

            if (endDate.HasValue)
            {
                dto = dto.Where(x => x.CreatedAt <= endDate).ToList();
            }

            return View(dto.ToPagedList(page,6));
        }
    }
}
