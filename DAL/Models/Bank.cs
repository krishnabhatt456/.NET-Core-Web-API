using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Bank
{
    public int BankId { get; set; }

    public string BankName { get; set; } = null!;

    public string BranchName { get; set; } = null!;

    public string Ifsccode { get; set; } = null!;

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? ContactNumber { get; set; }

    public int? EstablishedYear { get; set; }

    public string? Image { get; set; }
}
