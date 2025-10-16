namespace SkillSnap.Client.Services
{
    public class UserSessionService
    {
        public string? UserId { get; set; }
        public string? Role { get; set; }
        public int? CurrentEditingProjectId { get; set; }
    }
}
