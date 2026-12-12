namespace SRMS.Core.Features.SessionCore.Queries.Responses
{
    public class GetAllSessionResponse
    {

        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string userType { get; set; } = string.Empty;
        public bool? IsActive { get; set; }
        public string? RoleName { get; set; }
        public string TableNumber { get; set; } = string.Empty;
        public int FeedbackSourceId { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
