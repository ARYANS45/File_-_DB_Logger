using System;
using System.Collections.Generic;
using System.Text;

namespace LoggerManager
{
    internal abstract class Logger
    {
        public abstract void LogInfo(string astrInfo);
        public abstract void LogError(string astrError);
    }
}
