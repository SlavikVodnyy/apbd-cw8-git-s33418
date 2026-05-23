using System;

namespace apbd_cw8_git_s33418.Models
{
    public partial class Student
    {
        public string FullName => $"{FirstName} {LastName}";

        public bool HasAcademicEmail()
        {
            return Email.EndsWith("@students.example.edu", StringComparison.OrdinalIgnoreCase);
        }
    }
}
