using System;
using System.Collections.Generic;

namespace EfCoreconnect;

public partial class Student
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Surname { get; set; }

    public int? Deleted { get; set; }
}
