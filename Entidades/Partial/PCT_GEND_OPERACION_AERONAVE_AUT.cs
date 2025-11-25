using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_OPERACION_AERONAVE_AUT
    {
        public T_GEND_OPERACION_AERONAVE_AUT() { }

        [DataMember]
        public string XID_OPERACION_AERONAVE_AUT { get; set; }

        [DataMember]
        public string XID_MATERIAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_PERMISO_OPERACION { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }
    }
}
