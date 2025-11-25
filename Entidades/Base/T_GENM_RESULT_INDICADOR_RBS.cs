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
    public partial class T_GENM_RESULT_INDICADOR_RBS
    {
        [DataMember]
        public int ID_RESULT_INDICADOR_RBS { get; set; }

        [DataMember]
        public int ID_INDICADOR_RBS { get; set; }

        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string PROMEDIO { get; set; }

        [DataMember]
        public string DESVIACION { get; set; }

        [DataMember]
        public string AVE_1SD { get; set; }

        [DataMember]
        public string AVE_2SD { get; set; }

        [DataMember]
        public string AVE_3SD { get; set; }

        [DataMember]
        public string TARGET_LINE { get; set; }

        [DataMember]
        public string NIVEL { get; set; }

        [DataMember]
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
