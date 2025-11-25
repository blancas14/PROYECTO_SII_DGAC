using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_REGISTRADOR_VUELO
    {
        public T_GENM_REGISTRADOR_VUELO()
        {
        }

        [DataMember]
        public string XID_REGISTRADOR_VUELO { get; set; }

        [DataMember]
        public string XID_TIPO_REGISTRADOR_VUELO { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string DESCRIPCION_REGISTRADOR_VUELO { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_FABRICANTE { get; set; }
       
    }
}
