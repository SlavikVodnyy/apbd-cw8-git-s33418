using apbd_cw8_git_s33418.Models;

namespace apbd_cw8_git_s33418.DTOs
{
    public class StudentDashBoardDto
    {
        public int Id { get; set; }
        public string IndexNumber { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool ActiveStatus { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new();
        public List<SubmissionDto> Sumbissions { get; set; } = new();
    }
}
