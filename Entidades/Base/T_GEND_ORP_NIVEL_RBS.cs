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
    public partial class T_GEND_ORP_NIVEL_RBS
    {
        [DataMember]
        public int ID_ORP_NIVEL_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_ORP_RBS { get; set; }

        [DataMember]
        public int ID_NIVEL_ORP_RBS { get; set; }

        [DataMember]
        public string PESO { get; set; }

        [DataMember]
        public string PUNTAJE_X_PESO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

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
