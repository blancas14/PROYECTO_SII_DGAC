using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TRIPULANTE_INSPECCION
    {
        public T_GEND_TRIPULANTE_INSPECCION() { }

        [DataMember]
        public string XID_TRIPULANTE_INSPECCION { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public string XFECHA_APTO_MEDICO { get; set; }
    }
}
