using Microsoft.AspNetCore.Hosting;
using MunicipalServicesMvc.Models;
using Newtonsoft.Json;

namespace MunicipalServicesMvc.Repositories
{
    public class JsonIssueRepository : IIssueRepository
    {
        private readonly IWebHostEnvironment _env;
        private readonly List<Issue> _issues = new();

        private string Root => Path.Combine(_env.ContentRootPath, "App_Data");
        private string DataDir => Path.Combine(Root, "data");
        private string IssuesJson => Path.Combine(DataDir, "issues.json");
        private string AttachmentsDir => Path.Combine(Root, "attachments");

        public JsonIssueRepository(IWebHostEnvironment env)
        {
            _env = env;
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(AttachmentsDir);

            if (File.Exists(IssuesJson))
            {
                var json = File.ReadAllText(IssuesJson);
                var loaded = JsonConvert.DeserializeObject<List<Issue>>(json);
                if (loaded != null) _issues = loaded;
            }
        }

        public void Add(Issue issue) => _issues.Add(issue);
        public IEnumerable<Issue> GetAll() => _issues.ToArray();
        public Issue? Get(Guid id) => _issues.FirstOrDefault(i => i.Id == id);

        public void Save()
        {
            var json = JsonConvert.SerializeObject(_issues, Formatting.Indented);
            using var fs = new FileStream(IssuesJson, FileMode.Create, FileAccess.Write, FileShare.Read);
            using var sw = new StreamWriter(fs);
            sw.Write(json);
        }

        public (string IssuesPath, string AttachmentsRoot) Paths()
            => (IssuesJson, AttachmentsDir);
    }
}