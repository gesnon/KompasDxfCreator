using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KompasDxfCreator
{
    public class MyLogger
    {
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        public void CreateLogInfo(string message)
        {
            Logger.Info($"{message} {System.Security.Principal.WindowsIdentity.GetCurrent().Name}, время {DateTime.Now}");
        }
        public void CreateLogError(string message)
        {
            Logger.Error($"{message} {System.Security.Principal.WindowsIdentity.GetCurrent().Name}, время {DateTime.Now}");
        }

    }
}
