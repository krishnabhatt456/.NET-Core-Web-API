using COMMAN_UTILITY.Logger;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repo
{
    public class UserRepo : GenericRepository<User>
    {
        public UserRepo(BankingContext context, IMessageLogger logger) : base(context, logger)
        {
        }
    }
}
