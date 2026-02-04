using System;
using System.Collections.Generic;
using System.Text;

namespace COMMAN_UTILITY.Logger
{
    public interface IMessageLogger
    {
        public void Log(Exception message);
    }
}
