using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public class T_GENM_USER_FILE
    {
        public string FILE_TYPE { get; set; }
        public string FILE_PATH { get; set; }
        public string FILE_NAME { get; set; }
        public bool IS_DIRECTORY { get; set; }
        public string PARENT { get; set; }
        public string LAST_WRITE_TIME { get; set; }
        public string LENGTH { get; set; }
        public bool IS_UNAUTHORIZED { get; set; }
        public HttpPostedFileBase[] FILES { get; set; }
    }
}
