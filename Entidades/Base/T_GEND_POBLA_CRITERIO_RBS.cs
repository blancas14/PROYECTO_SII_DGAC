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
    public partial class T_GEND_POBLA_CRITERIO_RBS
    {
        [DataMember]
        public int ID_POBLA_CRITERIO_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_CRITERIO_ESPEC_RBS { get; set; }

        [DataMember]
        public int ID_POBLACION_RBS { get; set; }

        [DataMember]
        public int VALOR_MUESTRA { get; set; }
                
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
