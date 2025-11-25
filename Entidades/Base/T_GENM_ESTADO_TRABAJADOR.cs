using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_ESTADO_TRABAJADOR : BEPaginacion
    {
        [DataMember]
        public int ID_ESTADO_TRABAJADOR { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }
        [DataMember]
        [Display(Name = "Color")]
        public string COLOR { get; set; }

        [DataMember]
        [Display(Name = "Activo ?")]
        public bool FLG_ESTADO { get; set; }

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
