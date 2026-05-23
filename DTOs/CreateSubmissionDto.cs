namespace apbd_cw8_git_s33418.DTOs
{
    public class CreateSubmissionDto
    {
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public string RepositoryURL { get; set; } = string.Empty;
    }
}
