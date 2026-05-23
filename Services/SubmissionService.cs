using apbd_cw8_git_s33418.Data;
using apbd_cw8_git_s33418.DTOs;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s33418.Services
{
    public class SubmissionService : ISubmissionService
    {
        private readonly UniversityTasksDbContext _context;
        public SubmissionService (UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string? Error)> PostSumbisionAsync(CreateSubmissionDto request)
        {
            if (request == null || request.AssignmentId <= 0 || request.StudentId <= 0)
                return (false, "AssignmentId and StudentId must be positive numbers.");

            if (string.IsNullOrWhiteSpace(request.RepositoryURL) || !request.RepositoryURL.StartsWith("https://"))
                return (false, "RepositoryURL must be a non-empty https URL.");

            var studentId = request.StudentId;
            var assignmentId = request.AssignmentId;

            var student = await _context.Students.FindAsync(studentId);
            if (student == null) return (false, $"Student with id {studentId} was not found.");
            if (!student.IsActive) return (false, $"Student with id {studentId} is not active.");

            var assignment = await _context.Assignments.FirstOrDefaultAsync(a => a.AssignmentId == assignmentId);
            if (assignment == null) return (false, $"Assignment with id {assignmentId} was not found.");
            if (!assignment.IsPublished) return (false, $"Assignment with id {assignmentId} is not published.");

            var enrollment = await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.CourseId == assignment.CourseId && (e.Status == "Active" || e.Status == "Completed"));
            if (!enrollment) return (false, $"Student with id {studentId} is not enrolled in assignment course.");

            var alreadySubmitted = await _context.Submissions.AnyAsync(s => s.AssignmentId == assignmentId && s.StudentId == studentId);
            if (alreadySubmitted) return (false, "Submission already exists for this student and assignment.");

            var now = DateTime.UtcNow;
            var status = now > assignment.DueDate ? "Late" : "Submitted";

            var submission = new Models.Submission
            {
                AssignmentId = assignmentId,
                StudentId = studentId,
                RepositoryUrl = request.RepositoryURL,
                SubmittedAt = now,
                Score = null,
                Feedback = null,
                Status = status
            };

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> GradeSubmissionAsync(int idSubmission, GradeSubmissionDto request)
        {
            if (request == null)
                return (false, "Request body cannot be empty.");

            if (request.Score < 0)
                return (false, "Score cannot be lower than 0.");

            var submission = await _context.Submissions
                .Include(s => s.Assignment)
                .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

            if (submission == null)
                return (false, $"Submission with id {idSubmission} was not found.");

            if (request.Score > submission.Assignment.MaxPoints)
                return (false, $"Score cannot be higher than assignment max points ({submission.Assignment.MaxPoints}).");

            submission.Score = request.Score;
            submission.Feedback = request.Feedback;
            submission.Status = "Graded";

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteSubmissionAsync(int idSubmission)
        {
            var submission = await _context.Submissions
                .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

            if (submission == null)
                return (false, $"Submission with id {idSubmission} was not found.");

            if (string.Equals(submission.Status, "Graded", StringComparison.OrdinalIgnoreCase) || submission.Score != null)
                return (false, "A graded submission cannot be deleted.");

            _context.Submissions.Remove(submission);
            await _context.SaveChangesAsync();
            return (true, null);
        }
    }
}
