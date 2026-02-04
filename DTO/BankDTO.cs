using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public class BankDTO
    {
        [Key]
        public int BankId { get; set; }

        public string? BankName { get; set; } = null!;

        public string? BranchName { get; set; } = null!;

        public string? Ifsccode { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? ContactNumber { get; set; }

        public int? EstablishedYear { get; set; }
        public string? Image { get; set; }
    }
}
