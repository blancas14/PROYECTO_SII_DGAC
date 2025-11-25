using Entidades.Helpers;
using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PARTE_PREGUNTA_EXAMEN
    {
        [DataMember]
        public int ID_PARTE_PREGUNTA_EXAMEN { get; set; }

        [DataMember]
        public int ID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_ROL_PREGUNTA_PVE { get; set; }

        [DataMember]
        public int NRO_PARTE_PREG { get; set; }

        [DataMember]
        public string PROBLEMATICA { get; set; }

        [DataMember]
        public string URL_AUDIO_PROBLEMATICA { get; set; }

        [DataMember]
        public string URL_AUDIO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public int NRO_REPETICION { get; set; }

        [DataMember]
        public string URL_IMAGEN_1 { get; set; }

        [DataMember]
        public string URL_IMAGEN_2 { get; set; }

        [DataMember]
        public string URL_IMAGEN_3 { get; set; }

        [DataMember]
        public string URL_IMAGEN_4 { get; set; }

        [DataMember]
        public string PREGUNTA_1 { get; set; }

        [DataMember]
        public string PREGUNTA_2 { get; set; }

        [DataMember]
        public string PREGUNTA_3 { get; set; }

        [DataMember]
        public string PREGUNTA_4 { get; set; }

        [DataMember]
        public string PREGUNTA_5 { get; set; }

        [DataMember]
        public string PREGUNTA_6 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_1 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_2 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_3 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_4 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_5 { get; set; }

        [DataMember]
        [XmlTransformer]
        public string XML_OPCION_6 { get; set; }

        [DataMember]
        public int TIEMPO_LECTURA { get; set; }

        [DataMember]
        public int TIEMPO_PREPARACION { get; set; }

        [DataMember]
        public int TIEMPO_RESPUESTA { get; set; }

        [DataMember]
        public bool FLG_RPTA_INTERACCION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
    }
}