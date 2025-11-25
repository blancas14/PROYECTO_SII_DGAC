using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PREG_EXAM_CALIBRACION
    {
        [DataMember]
        public int ID_PREG_EXAM_CALIBRACION { get; set; }

        [DataMember]
        public int ID_BANCO_PREG_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_CALIBRACION_TEST_PVE { get; set; }

        [DataMember]
        public int NRO_PREGUNTA { get; set; }

        [DataMember]
        public string XML_RPTA_1 { get; set; }

        [DataMember]
        public string XML_RPTA_2 { get; set; }

        [DataMember]
        public string XML_RPTA_3 { get; set; }

        [DataMember]
        public string XML_RPTA_4 { get; set; }

        [DataMember]
        public int PUNTAJE_RPTA { get; set; }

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
