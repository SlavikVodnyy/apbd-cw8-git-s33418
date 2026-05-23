
namespace apbd_cw8_git_s33418.DTOs
{
    public class CourseDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Credits { get; set; }
        public int AssignmentCount { get; set; }

    }
}
