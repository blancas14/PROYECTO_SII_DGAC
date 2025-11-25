using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_BANCO_PREG_COMLING_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_BANCO_PREG_COMLING_PVE { get; set; }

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
        public string XML_OPCION_1 { get; set; }

        [DataMember]
        public string XML_OPCION_2 { get; set; }

        [DataMember]
        public string XML_OPCION_3 { get; set; }

        [DataMember]
        public string XML_OPCION_4 { get; set; }

        [DataMember]
        public int PUNTAJE { get; set; }

        [DataMember]
        public int TIEMPO_RESPUESTA { get; set; }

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
