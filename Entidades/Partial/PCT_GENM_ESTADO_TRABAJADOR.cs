using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ESTADO_TRABAJADOR
    {
        public T_GENM_ESTADO_TRABAJADOR() { }
        [DataMember]
        public string XID_ESTADO_TRABAJADOR { get; set; }
    }
}
