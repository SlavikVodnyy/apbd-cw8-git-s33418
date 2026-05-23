using Microsoft.VisualBasic;

namespace apbd_cw8_git_s33418.Models
{
    public partial class Assignment
    {
        public bool IsOverdue(DateTime now)
        {
            if (DueDate < now) { return true; }
            return false;
        }
    }
}
