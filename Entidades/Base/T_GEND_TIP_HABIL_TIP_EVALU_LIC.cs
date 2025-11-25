using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TIP_HABIL_TIP_EVALU_LIC
    {        

        [DataMember]
        public int ID_TIP_HABIL_TIP_EVALU_LIC { get; set; }

        [DataMember]
        public int ID_TIPO_HABILITACION_LIC { get; set; }

        [DataMember]
        public int ID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
    }
}
