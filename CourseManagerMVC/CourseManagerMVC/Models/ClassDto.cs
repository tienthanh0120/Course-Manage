namespace CourseManagerMVC.Models
{
    public partial class ClassDto
    {
        public string? SubjectName { get; set; }
        public string TeacherName { get; set; }
        public int ClassId { get; set; }
        public string ClassCode { get; set; }
        public int SubjectId { get; set; }
        public int Slot { get; set; }
        public int? ClassEmpty { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string DaySlot1 { get; set; }
        public string DaySlot2 { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
    }

}
