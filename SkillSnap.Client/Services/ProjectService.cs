using System.Net.Http.Json;
using SkillSnap.Shared.Models;

namespace SkillSnap.Client.Services
{
    public class ProjectService
    {
        private readonly HttpClient _http;

        public ProjectService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Project>> GetProjectsAsync()
        {
            return await _http.GetFromJsonAsync<List<Project>>("https://localhost:5000/api/projects")
                   ?? new List<Project>();
        }

        public async Task AddProjectAsync(Project newProject)
        {
            await _http.PostAsJsonAsync("https://localhost:5000/api/projects", newProject);
        }
    }
}
