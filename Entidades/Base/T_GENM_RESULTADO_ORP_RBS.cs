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
    public partial class T_GENM_RESULTADO_ORP_RBS
    {
        [DataMember]
        public int ID_RESULTADO_ORP_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_01 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_02 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_03 { get; set; }

        [DataMember]
        public int TOTAL_NIVEL_NA { get; set; }        

        [DataMember]
        public int TOTAL_PREGUNTA_NIVEL { get; set; }

        [DataMember]
        public string PUNTAJE_TOTAL { get; set; }

        [DataMember]
        public int NUM_CATEGORIA { get; set; }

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
