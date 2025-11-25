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
    public partial class T_MAE_CATEGORIA_CAPACITACION : BEPaginacion
    {
        [DataMember]
        public int ID_CATEGORIA_CAPACITACION { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Situación")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public int ID_CATEGORIA_ORIGEN { get; set; }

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
