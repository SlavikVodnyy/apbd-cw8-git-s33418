using apbd_cw8_git_s33418.DTOs;
namespace apbd_cw8_git_s33418.Services
{
    public interface ISubmissionService
    {
        Task<(bool Success, string? Error)> PostSumbisionAsync(CreateSubmissionDto request);
        Task<(bool Success, string? Error)> GradeSubmissionAsync(int idSubmission, GradeSubmissionDto request);
        Task<(bool Success, string? Error)> DeleteSubmissionAsync(int idSubmission);
    }
}
