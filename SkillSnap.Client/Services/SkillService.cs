using System.Net.Http.Json;
using SkillSnap.Shared.Models;

namespace SkillSnap.Client.Services
{
    public class SkillService
    {
        private readonly HttpClient _http;

        public SkillService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Skill>> GetSkillsAsync()
        {
            return await _http.GetFromJsonAsync<List<Skill>>("https://localhost:5000/api/skills")
                   ?? new List<Skill>();
        }

        public async Task AddSkillAsync(Skill newSkill)
        {
            await _http.PostAsJsonAsync("https://localhost:5000/api/skills", newSkill);
        }
    }
}
