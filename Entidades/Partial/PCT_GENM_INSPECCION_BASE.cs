using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECCION_BASE
    {
        public T_GENM_INSPECCION_BASE()
        {
        }

        [DataMember]
        public string XID_INSPECCION_BASE { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public string TIPO_INSPECCION { get; set; }

        [DataMember]
        public string MES { get; set; }

        [DataMember]
        public string TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public string XFLG_VALIDAR { get; set; }

        [DataMember]
        public string XLEVANTADO { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string DES_ANO { get; set; }
    }
}
