using System;
using System.Collections.Generic;

namespace StudentManagement.Models;

public partial class Student
{
    public string StudentId { get; set; } = null!;

    public string StudentName { get; set; } = null!;

    public DateOnly? StudentDob { get; set; }

    public string? StudentGender { get; set; }

    public string? StudentAddress { get; set; }
}
