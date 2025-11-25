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
    public partial class T_GEND_OFICIO_DISCREPANCIA : BEPaginacion
    {
        [DataMember]
        public int ID_OFICIO_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public int ID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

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
