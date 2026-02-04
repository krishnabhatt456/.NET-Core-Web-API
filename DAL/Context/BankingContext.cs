using DTO;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Models
{
 public   partial class BankingContext
    {
        public DbSet<BankDTO> bankDTOs { get; set; }

    }
}
