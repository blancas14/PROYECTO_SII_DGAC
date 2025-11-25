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
    public partial class T_GEND_IDE_CRITERIO_RBS
    {
        [DataMember]
        public int ID_IDE_CRITERIO_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_CRITERIO_IDE_RBS { get; set; }

        [DataMember]
        public int ID_NIVEL_IDE_RBS { get; set; }

        [DataMember]
        public int PUNTAJE { get; set; }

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
