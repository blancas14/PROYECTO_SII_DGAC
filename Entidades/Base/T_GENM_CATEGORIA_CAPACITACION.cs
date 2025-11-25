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
    public partial class T_GENM_CATEGORIA_CAPACITACION : BEPaginacion
    {
        [DataMember]
        public int ID_HCATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        public int ID_CATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        [Display(Name="Tiene Frecuencia?:")]
        public bool FLG_FRECUENCIA { get; set; }

        [DataMember]
        [Display(Name="Meses:")]
        public string FRECUENCIA { get; set; }

        [DataMember]
        [Display(Name = "Dirigido a :")]
        public bool FLG_GENERICO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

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
