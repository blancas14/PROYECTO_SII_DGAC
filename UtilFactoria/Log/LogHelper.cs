using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria.Log
{
    public static class LogHelper
    {
        public static void Configure()
        {
            Log4NetWrapper.Configure();
        }

        public static ILogger GetLogger(Type type)
        {
            return new Log4NetWrapper(type);
        }
    }
}
