using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_LICENCIA_NO
    {
        public T_GENM_DATOS_LICENCIA_NO() {}

        [DataMember]
        public string XID_DATOS_LICENCIA_NO { get; set; }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public bool FLG_RESULT { get; set; }

        [DataMember]
        public string FLG_VENCIDO_TRIPULANTE { get; set; }

        [DataMember]
        public string XFECHA_APTO_MEDICO { get; set; }
        
    }
}
