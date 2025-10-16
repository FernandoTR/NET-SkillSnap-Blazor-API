using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SkillSnap.Shared.Models;

namespace SkillSnap.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly SkillSnapContext _context;
        private readonly IMemoryCache _cache;

        public ProjectsController(SkillSnapContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // GET: api/projects
        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            const string cacheKey = "projects";

            if (!_cache.TryGetValue(cacheKey, out List<Project> projects))
            {
                projects = await _context.Projects
                                         .AsNoTracking()
                                         .Include(p => p.PortfolioUser)
                                         .ToListAsync();

                // Cache por 5 minutos
                _cache.Set(cacheKey, projects, TimeSpan.FromMinutes(5));
            }

            return Ok(projects);
        }

        // POST: api/projects
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Project>> AddProject(Project newProject)
        {
            if (newProject == null)
                return BadRequest("Invalid project data.");

            _context.Projects.Add(newProject);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProjects), new { id = newProject.Id }, newProject);
        }
    }
}
