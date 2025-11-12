using CourseManagerMVC.Models;
using System;
using System.Collections.Generic;

namespace CourseManagerMVC.Models;

public partial class Class
{
    public int ClassId { get; set; }
    public string ClassCode { get; set; }
    public int SubjectId { get; set; }
    public string SubjectName { get; set; }
    public string TeacherName { get; set; }

    public int Slot { get; set; }

    public int? ClassEmpty { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? ClassStatus { get; set; }

    public string? DaySlot1 { get; set; }

    public string? DaySlot2 { get; set; }

    

}
