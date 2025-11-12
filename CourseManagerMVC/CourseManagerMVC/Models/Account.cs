using System;
using System.Collections.Generic;

namespace CourseManagerMVC.Models;

public partial class Account
{
    public int AccountId { get; set; }

    public string AccountName { get; set; } = null!;

    public string AccountPassword { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string? UserPhone { get; set; }

    public DateTime? Dob { get; set; }

    public int? NumberOfClass { get; set; }

    public int UserRole { get; set; }
    public int Status { get; set; }

    
}
