using IdentityMailProject.Enums;

namespace IdentityMailProject.DTOs.AdminDtos
{
    public class AdminReportListDto
    {
        public int Id { get; set; }
        public string Reason { get; set; }
        public ReportStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MessageSubject { get; set; }
        public string MessageBody { get; set; }
        public string SenderName { get; set; }
        public string ReporterName { get; set; }
        public string? ReporterProfileImage { get; set; }
        public int MessageId { get; set; }
        public string ReporterEmail { get; set; }
        public DateTime MessageSendDate { get; set; }
    }
}
