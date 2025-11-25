using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_PARTICIPACION
    {
        public T_GENM_TIPO_PARTICIPACION() { }

        [DataMember]
        public string XID_TIPO_PARTICIPACION { get; set; }
    }
}
