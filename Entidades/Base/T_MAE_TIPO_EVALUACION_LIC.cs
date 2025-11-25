using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIPO_EVALUACION_LIC :BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_EVALUACION_LIC { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Licencia")]
        public bool FLG_LICENCIA { get; set; }

        [DataMember]
        [Display(Name = "Habilitación")]
        public bool FLG_HABILITACION { get; set; }

        [DataMember]
        [Display(Name = "Prórroga")]
        public bool FLG_PRORROGA { get; set; }
        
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

        [DataMember]
        [Display(Name = "Perido Vencimiento")]
        public int PERIODO_VENCIMIENTO { get; set; }

        public int PERIODO_VENCIMIENTO2 { get; set; }
    }
}
