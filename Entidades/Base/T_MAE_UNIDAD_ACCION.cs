using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UNIDAD_ACCION : BEPaginacion
    {
        [DataMember]
        public int ID_UNIDAD_ACCION { get; set; }

        [DataMember]
        public int ID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public int ID_ESTADO_INFRACCION { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FECH_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FECH_ACT { get; set; }
    }
}
