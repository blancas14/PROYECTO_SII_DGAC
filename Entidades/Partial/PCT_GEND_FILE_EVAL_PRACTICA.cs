using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_FILE_EVAL_PRACTICA
    {
        public T_GEND_FILE_EVAL_PRACTICA() { }

        [DataMember]
        public string XID_FILE_EVAL_PRACTICA { get; set; }

        [DataMember]
        public string XID_EVAL_PRACTICA_ONLINE { get; set; }

    }
}
