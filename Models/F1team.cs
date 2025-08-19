using System;
using System.Collections.Generic;

namespace SimpleAPI.Models;

public partial class F1team
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Team { get; set; } = null!;

    public int DriverNumber { get; set; }
}
