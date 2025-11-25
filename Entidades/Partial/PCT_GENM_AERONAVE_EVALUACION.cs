using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    
    public partial class T_GENM_AERONAVE_EVALUACION
    {
        public T_GENM_AERONAVE_EVALUACION() { }

        [DataMember]
        public string XID_AERONAVE_EVALUACION { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMPLEMENTARIA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string XFECHA_CERTIFICADO { get; set; }
    }
}
