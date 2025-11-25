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
    public partial class T_GENM_POBLACION_RBS
    {
        [DataMember]
        public int ID_POBLACION_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_POBLACION_RBS { get; set; }

        [DataMember]
        public int ID_TIPO_INSTENSIDAD_RBS { get; set; }

        [DataMember]
        public string COLUMNA_MATRIZ { get; set; }

        [DataMember]
        public int VALOR { get; set; }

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
