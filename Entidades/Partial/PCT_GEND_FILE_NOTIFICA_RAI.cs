using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FILE_NOTIFICA_RAI
    {
        public T_GEND_FILE_NOTIFICA_RAI() { }

        [DataMember]
        public string XID_FILE_NOTIFICA_RAI { get; set; }
    }
}
