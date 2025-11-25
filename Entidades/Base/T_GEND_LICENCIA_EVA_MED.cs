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
    public partial class T_GEND_LICENCIA_EVA_MED
    {
        [DataMember]
        public int ID_LICENCIA_EVA_MED { get; set; }
        [DataMember]
        public int ID_LICENCIA { get; set; }
        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public int ID_RES_EVAL_EXAMEN { get; set; }
        [DataMember]
        public int ID_TRAMITE_EVALUACION { get; set; }
        [DataMember]
        public int NUMERO_CERTIFICADO { get; set; }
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

        [DataMember]
        public DateTime? FECHA_VENCIMIENTO { get; set; }
    }
}
