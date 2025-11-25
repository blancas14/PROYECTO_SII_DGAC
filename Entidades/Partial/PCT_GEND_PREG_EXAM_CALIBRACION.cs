using Entidades.Base;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PREG_EXAM_CALIBRACION
    {
        [DataMember]
        public string XID_PREG_EXAM_CALIBRACION { get; set; }

        [DataMember]
        public string XID_BANCO_PREG_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_CALIBRACION_TEST_PVE { get; set; }

        [DataMember]
        public string XID_EVALUADOR_PVE { get; set; }

        [DataMember]
        public string URL_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public string PREGUNTA_1 { get; set; }

        [DataMember]
        public string PREGUNTA_2 { get; set; }

        [DataMember]
        public string PREGUNTA_3 { get; set; }

        [DataMember]
        public string PREGUNTA_4 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_01 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_02 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_03 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_04 { get; set; }

        [DataMember]
        public int TIEMPO_RESPUESTA { get; set; }

        [DataMember]
        public int NRO_TOTAL_PREGUNTA { get; set; }

        [DataMember]
        public bool FLG_ULTIMA_PREGUNTA { get; set; }
    }
}
