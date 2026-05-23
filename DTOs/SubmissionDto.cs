using System.ComponentModel.DataAnnotations;

namespace apbd_cw8_git_s33418.DTOs
{
    public class SubmissionDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        [Required]
        public AssignmentDto Assignment { get; set; } = null!;
        public string RepositoryURL { get; set; } = string.Empty;
        public bool Status { get; set; }
        public string Feedback { get; set; } = string.Empty;
    }
}
