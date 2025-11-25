using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_OFICIO_DISCREPANCIA
    {
        public T_GEND_OFICIO_DISCREPANCIA() { }

        [DataMember]
        public string XID_OFICIO_DISCREPANCIA { get; set; }

        [DataMember]
        public string XID_INSPECCION { get; set; }

        [DataMember]
        public string XID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_DISCREPANCIA { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XID_ESTADO_DISCREPANCIA_DS { get; set; }

        [DataMember]
        public string XID_INSPECCION_AVSEC { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }
        
    }
}
