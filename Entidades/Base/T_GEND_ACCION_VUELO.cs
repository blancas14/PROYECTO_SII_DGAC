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
    public partial class T_GEND_ACCION_VUELO
    {
        [DataMember]
        public int ID_ACCION_VUELO { get; set; }

        [DataMember]
        public int ID_ACCION { get; set; }

        [DataMember]
        public int ID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        [Display(Name = "Observacion")]
        public string OBSERVACION { get; set; }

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
    }
}
