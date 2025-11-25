using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MEDICO_EVALUADOR : BEPaginacion
    {
        [DataMember]
        public int ID_MEDICO_EVALUADOR { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_TIPO_CENTRO_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Cargo")]
        public string CARGO { get; set; }
        
        [DataMember]
        [Display(Name = "Rango")]
        public string RANGO { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
