using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_CALENDARIO_ALERTA_JIAC
    {
        public T_GEND_CALENDARIO_ALERTA_JIAC()
        {
        }
        [DataMember]
        public string XID_CALENDARIO_ALERTA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Alerta :")]
        public string XID_ALERTA { get; set; }

        [DataMember]
        public string XID_INFRACCION { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }

        [DataMember]
        public string ID_MES { get; set; }

        [DataMember]
        public List<T_GENM_ALERTA_JIAC> T_Genm_AlertaJIAC { get; set; }

        [DataMember]
        public string DESC_ALERTA { get; set; }

        [DataMember]
        public string NOMBRE_INFRACTOR { get; set; }

        [DataMember]
        public List<T_GENM_ALERTA_JIAC> l_GENM_ALERTA_JIAC { get; set; }

        [DataMember]
        public string XID_ANO { get; set; }

        [DataMember]
        public string XID_MES { get; set; }

    }
}
