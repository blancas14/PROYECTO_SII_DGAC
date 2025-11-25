using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilFactoria.Log
{
    public interface ILogger
    {
        void Debug(string mensaje);
        void Error(string mensaje);
        void Error(string mensaje, Exception ex);
        void Info(string mensaje);
    }
}
