using Microsoft.AspNetCore.Mvc;
using MunicipalServicesMvc.Models;
using MunicipalServicesMvc.Repositories;
using MunicipalServicesMvc.ViewModels;

namespace MunicipalServicesMvc.Controllers
{
    public class IssuesController : Controller
    {
        private readonly IIssueRepository _repo;
        private readonly long _maxUploadBytes = 10 * 1024 * 1024; // 10MB

        public IssuesController(IIssueRepository repo) => _repo = repo;

        [HttpGet]
        public IActionResult Create()
        {
            return View(new IssueCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IssueCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var issue = new Issue
            {
                Title = vm.Title.Trim(),
                Description = vm.Description.Trim(),
                Location = vm.Location.Trim(),
                Category = vm.Category!.Value
            };

            // handle files
            if (vm.Attachments?.Any() == true)
            {
                var (_, attachRoot) = _repo.Paths();
                var issueDir = Path.Combine(attachRoot, issue.Id.ToString());
                Directory.CreateDirectory(issueDir);

                foreach (var f in vm.Attachments)
                {
                    if (f.Length == 0 || f.Length > _maxUploadBytes) continue;

                    var safeName = Path.GetFileName(f.FileName);
                    var destPath = Path.Combine(issueDir, safeName);
                    await using var fs = new FileStream(destPath, FileMode.Create);
                    await f.CopyToAsync(fs);

                    // store relative path for later display/download
                    var rel = Path.Combine("App_Data", "attachments", issue.Id.ToString(), safeName)
                                .Replace("\\", "/");
                    issue.AttachmentPaths.Add(rel);
                }
            }

            _repo.Add(issue);
            _repo.Save();

            TempData["Success"] = "Issue submitted successfully.";
            return RedirectToAction(nameof(Create));
        }
    }
}