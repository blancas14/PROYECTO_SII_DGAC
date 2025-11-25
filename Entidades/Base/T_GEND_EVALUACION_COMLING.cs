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
    public partial class T_GEND_EVALUACION_COMLING
    {
        [DataMember]
        public int ID_EVALUACION_COMLING_PREG { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int NRO_PREGUNTA { get; set; }

        [DataMember]
        public bool FLG_PREG_SECCION { get; set; }

        [DataMember]
        public bool FLG_PREG_PARTE { get; set; }

        [DataMember]
        public bool FLG_PENDIENTE { get; set; }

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
