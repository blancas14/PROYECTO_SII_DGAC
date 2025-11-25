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
    public partial class T_MAE_UNIDAD_ORGANICA : BEPaginacion
    {
        [DataMember]
        public int ID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Acordeón?")]
        public bool FLG_ACORDEON { get; set; }

        [DataMember]
        [Display(Name = "Acordeón?")]
        public string STR_ACORDEON { get; set; }

        [DataMember]
        [Display(Name = "Orden")]
        public string ORDEN { get; set; }

        public int ID_UNIDAD_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }
    }
}
