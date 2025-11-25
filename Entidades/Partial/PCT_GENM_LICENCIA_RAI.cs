using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_LICENCIA_RAI
    {
        public T_GENM_LICENCIA_RAI() { }

        [DataMember]
        public string XID_LICENCIA_RAI { get; set; }

        [DataMember]
        public string XID_AERONAVE_RAI { get; set; }

        [DataMember]
        public bool FLG_RESULT { get; set; }

        [DataMember]
        public string FLG_VENCIDO_TRIPULANTE { get; set; }

        [DataMember]
        public string XFECHA_APTO_MEDICO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Licencia")]
        public string XID_TIPO_LICENCIA { get; set; }


    }
}
