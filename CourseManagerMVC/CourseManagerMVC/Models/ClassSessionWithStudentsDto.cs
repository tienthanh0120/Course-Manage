using CourseManagerMVC.Controllers;

namespace CourseManagerMVC.Models
{
    public partial class ClassSessionWithStudentsDto
    {
        public int SessionId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public List<StudentAttendanceDto> Students { get; set; } = new();
    }

}
