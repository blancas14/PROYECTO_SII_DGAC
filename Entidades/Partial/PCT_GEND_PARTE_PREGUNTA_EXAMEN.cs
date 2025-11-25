using Entidades.Base;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public partial class T_GEND_PARTE_PREGUNTA_EXAMEN
    {
        [DataMember]
        [Encryption("ID_PARTE_PREGUNTA_EXAMEN")]
        public string XID_PARTE_PREGUNTA_EXAMEN { get; set; }

        [DataMember]
        [Encryption("ID_PREGUNTA_EXAMEN_PVE")]
        public string XID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        [Encryption("ID_ROL_PREGUNTA_PVE")]
        public string XID_ROL_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string AUDIO_PROBLEMATICA { get; set; }

        [DataMember]
        public string MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string AUDIO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public string IMAGEN_1 { get; set; }

        [DataMember]
        public string IMAGEN_2 { get; set; }

        [DataMember]
        public string IMAGEN_3 { get; set; }

        [DataMember]
        public string IMAGEN_4 { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_01 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_02 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_03 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_04 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_05 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_06 { get; set; }

        [DataMember]
        public string RPTA_URL_AUDIO { get; set; }

        [DataMember]
        public string RPTA_TEXTO { get; set; }

        [DataMember]
        public string RPTA_XML_1 { get; set; }

        [DataMember]
        public string RPTA_XML_2 { get; set; }

        [DataMember]
        public string RPTA_XML_3 { get; set; }

        [DataMember]
        public string RPTA_XML_4 { get; set; }

        [DataMember]
        public string RPTA_URL_AUDIO_ROL { get; set; }

        [DataMember]
        public string URL_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public string URL_IMAGEN_ROL { get; set; }

        [DataMember]
        public string DESC_ROL { get; set; }
    }
}
