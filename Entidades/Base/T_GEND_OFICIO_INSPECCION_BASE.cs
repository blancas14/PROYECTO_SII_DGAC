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
    public partial class T_GEND_OFICIO_INSPECCION_BASE
    {
        [DataMember]
        public int ID_OFICIO_INSPECCION_BASE { get; set; }

        [DataMember]
        public int ID_INSPECCION_BASE { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION_BASE_REF { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
