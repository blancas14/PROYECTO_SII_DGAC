using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ENTIDAD_FINANCIERA : BEPaginacion
    {
        [DataMember]
        public int ID_HPERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "RUC:")]
        public string RUC { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public string RAZON_SOCIAL { get; set; }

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
