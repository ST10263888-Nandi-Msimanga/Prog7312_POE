using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.Repositories
{
    public interface IIssueRepository
    {
        void Add(Issue issue);
        IEnumerable<Issue> GetAll();
        Issue? Get(Guid id);
        void Save();
        (string IssuesPath, string AttachmentsRoot) Paths();
    }
}