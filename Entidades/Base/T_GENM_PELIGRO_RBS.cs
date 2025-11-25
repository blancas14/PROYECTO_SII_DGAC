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
    public partial class T_GENM_PELIGRO_RBS
    {
        [DataMember]
        public int ID_PELIGRO_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_PELIGRO_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_RBS { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string TEXTO { get; set; }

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
