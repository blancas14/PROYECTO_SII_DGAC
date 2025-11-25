using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_MODALIDAD
    {
        public T_GENM_TIPO_MODALIDAD() { }

        [DataMember]
        public string XID_TIPO_MODALIDAD { get; set; }
    }
}
