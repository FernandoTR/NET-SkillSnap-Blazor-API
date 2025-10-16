using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillSnap.Shared.Models;

namespace SkillSnap.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly SkillSnapContext _context;

        public SkillsController(SkillSnapContext context)
        {
            _context = context;
        }

        // GET: api/skills
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Skill>>> GetSkills()
        {
            var skills = await _context.Skills.ToListAsync();
            return Ok(skills);
        }

        // POST: api/skills
        [HttpPost]
        public async Task<ActionResult<Skill>> AddSkill(Skill newSkill)
        {
            if (newSkill == null)
                return BadRequest("Invalid skill data.");

            _context.Skills.Add(newSkill);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSkills), new { id = newSkill.Id }, newSkill);
        }
    }
}
