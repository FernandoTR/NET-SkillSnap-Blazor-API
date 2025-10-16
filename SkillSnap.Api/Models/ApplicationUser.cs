using Microsoft.AspNetCore.Identity;

namespace SkillSnap.Api.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Puedes agregar propiedades adicionales si deseas
        public string? FullName { get; set; }
    }
}
