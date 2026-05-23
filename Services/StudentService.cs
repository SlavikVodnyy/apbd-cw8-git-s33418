using apbd_cw8_git_s33418.Data;
using apbd_cw8_git_s33418.DTOs;
using apbd_cw8_git_s33418.Models;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s33418.Services
{
    public class StudentService : IStudentService
    {
        private readonly UniversityTasksDbContext _context;

        public StudentService(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<StudentDashBoardDto?> GetStudentByIdAsync(int id)
        {
            var student = await _context.Students
                .AsNoTracking()
                .Include(st => st.Enrollments)
                    .ThenInclude(e => e.Course)
                .Include(st => st.Submissions)
                    .ThenInclude(s => s.Assignment)
                .FirstOrDefaultAsync(st => st.StudentId == id);

            if (student == null)
            {
                return null;
            }

            var assignmentIds = student.Submissions
                .Select(sub => sub.AssignmentId)
                .Distinct()
                .ToList();

            var submissionCounts = await _context.Submissions
                .AsNoTracking()
                .Where(sub => assignmentIds.Contains(sub.AssignmentId))
                .GroupBy(sub => sub.AssignmentId)
                .Select(group => new
                {
                    AssignmentId = group.Key,
                    Count = group.Count()
                })
                .ToDictionaryAsync(item => item.AssignmentId, item => item.Count);

            var enrollments = student.Enrollments.Select(enrollment => new Enrollment
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrolledAt = enrollment.EnrolledAt,
                Status = enrollment.Status,
                Course = new Course
                {
                    CourseId = enrollment.Course.CourseId,
                    Code = enrollment.Course.Code,
                    Name = enrollment.Course.Name,
                    Credits = enrollment.Course.Credits,
                    IsActive = enrollment.Course.IsActive
                }
            }).ToList();

            return new StudentDashBoardDto
            {
                Id = student.StudentId,
                IndexNumber = student.IndexNumber,
                FullName = student.FullName,
                ActiveStatus = student.IsActive,
                Enrollments = enrollments,
                Sumbissions = student.Submissions.Select(sub => new SubmissionDto
                {
                    Id = sub.SubmissionId,
                    StudentId = student.StudentId,
                    Assignment = new AssignmentDto
                    {
                        Id = sub.Assignment.AssignmentId,
                        Title = sub.Assignment.Title,
                        DueDate = sub.Assignment.DueDate,
                        MaxPoints = sub.Assignment.MaxPoints,
                        PublishedStatus = sub.Assignment.IsPublished,
                        SubmissionCount = submissionCounts.GetValueOrDefault(sub.AssignmentId)
                    },
                    RepositoryURL = sub.RepositoryUrl,
                    Status = string.Equals(sub.Status, "Accepted", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(sub.Status, "True", StringComparison.OrdinalIgnoreCase),
                    Feedback = sub.Feedback ?? string.Empty
                }).ToList()
            };
        }
    }
}
