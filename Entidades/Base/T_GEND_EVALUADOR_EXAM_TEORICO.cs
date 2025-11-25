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
    public partial class T_GEND_EVALUADOR_EXAM_TEORICO
    {
        [DataMember]
        public int ID_EVALUADOR_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_DGAC { get; set; }

        [DataMember]
        public int ID_TIPO_EXAMEN_PVE { get; set; }

        [DataMember]
        public string COD_EVALUADOR_EXAMEN_PVE { get; set; }

        [DataMember]
        public bool FLG_CONECTADO { get; set; }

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
