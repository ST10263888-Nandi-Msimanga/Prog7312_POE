using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using MunicipalServicesMvc.Models;

namespace MunicipalServicesMvc.ViewModels
{
    public class IssueCreateViewModel
    {
        [Required, StringLength(80)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public IssueCategory? Category { get; set; }

        // Multiple file upload
        public List<IFormFile>? Attachments { get; set; }
    }
}