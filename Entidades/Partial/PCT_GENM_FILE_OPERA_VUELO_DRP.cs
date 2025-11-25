using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FILE_OPERA_VUELO_DRP
    {
        public T_GENM_FILE_OPERA_VUELO_DRP() { }

        [DataMember]
        public string XID_FILE_OPERACION { get; set; }
        [DataMember]
        public string XID_FORMATO_OPERACION { get; set; }
    }
}
