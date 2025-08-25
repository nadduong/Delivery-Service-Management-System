using System;
using System.Collections.Generic;

namespace DeliveryService.Models;

public partial class Salary
{
    public int SalaryId { get; set; }

    public int UserId { get; set; }

    public int Month { get; set; }

    public int Year { get; set; }

    public decimal TotalWeight { get; set; }

    public decimal SalaryAmount { get; set; }

    public virtual User User { get; set; } = null!;
}
