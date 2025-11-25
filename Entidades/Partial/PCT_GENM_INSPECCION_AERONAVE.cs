using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_AERONAVE
    {
        public T_GENM_INSPECCION_AERONAVE() { }

        [DataMember]
        public string XID_INSPECCION_AERONAVE { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_INSPECCION_LISTA_DSA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string XFECHA_CERTIFICADO { get; set; }

    }
}
