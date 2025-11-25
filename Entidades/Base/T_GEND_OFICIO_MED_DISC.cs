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
    public partial class T_GEND_OFICIO_MED_DISC
    {
        [DataMember]
        public int ID_OFICIO_MED_DISC { get; set; }

        [DataMember]
        public int ID_OFICIO_MEDICO { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA_MEDICO { get; set; }

        [DataMember]
        public int ID_ESTADO_DISCREPANCIA_DS { get; set; }

        [DataMember]
        public DateTime FECHA_VENCIMIENTO { get; set; }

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
