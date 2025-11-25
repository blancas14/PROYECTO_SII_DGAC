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
    public partial class T_GENM_RESULTADO_MATRIZ_RBS
    {
        [DataMember]
        public int ID_RESULTADO_MATRIZ_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string PUNTAJE_IDR { get; set; }

        [DataMember]
        public string PUNTAJE_IDE { get; set; }

        [DataMember]
        public string PUNTAJE_IDR_IDE { get; set; }

        [DataMember]
        public int ID_TIPO_INSTENSIDAD_RBS { get; set; }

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
