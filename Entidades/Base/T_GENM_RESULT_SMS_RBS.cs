using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_RESULT_SMS_RBS
    {
        [DataMember]
        public int ID_RESULT_SMS_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int TOTAL_PREGUNTAS { get; set; }

        [DataMember] 
        public string TOTAL_PESO { get; set; }

        [DataMember]
        public string TOTAL_PUNTAJE { get; set; }

        [DataMember]
        public string MEDIA_PONDERADA { get; set; }

        [DataMember]
        public string PUNTUACION { get; set; }

        [DataMember]
        public string CONDICION { get; set; }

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
