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
    public partial class T_GENM_PREGUNTA_EXAMEN_PVE
    {
        public T_GENM_PREGUNTA_EXAMEN_PVE()
        {
            List_Parte_Pregunta_Examen = new List<T_GEND_PARTE_PREGUNTA_EXAMEN>();
        }

        [DataMember]
        public string XID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_VERSION_EXAMEN_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_PREGUNTA_PVE { get; set; }

        [DataMember]
        public int ID_FORMATO_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string DESC_FORMATO_PREGUNTA { get; set; }

        [DataMember]
        public bool FLG_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public string AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_PVE { get; set; }

        [DataMember]
        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> List_Parte_Pregunta_Examen { get; set; }

        #region T_GEND_PARTE_PREGUNTA_EXAMEN
        [DataMember]
        public string XID_PARTE_PREGUNTA_EXAMEN { get; set; }

        [DataMember]
        public string XID_ROL_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string PROBLEMATICA { get; set; }

        [DataMember]
        public string URL_AUDIO_PROBLEMATICA { get; set; }

        [DataMember]
        public string AUDIO_PROBLEMATICA { get; set; }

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
        public int TIEMPO_PREPARACION { get; set; }

        [DataMember]
        public int TIEMPO_RESPUESTA { get; set; }

        [DataMember]
        public string IMAGEN_1 { get; set; }

        [DataMember]
        public string IMAGEN_2 { get; set; }

        [DataMember]
        public string IMAGEN_3 { get; set; }

        [DataMember]
        public string IMAGEN_4 { get; set; }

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
        public string XML_OPCION_1 { get; set; }

        [DataMember]
        public string XML_OPCION_2 { get; set; }

        [DataMember]
        public string XML_OPCION_3 { get; set; }

        [DataMember]
        public string XML_OPCION_4 { get; set; }

        [DataMember]
        public string XML_OPCION_5 { get; set; }

        [DataMember]
        public string XML_OPCION_6 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_1 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_2 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_3 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_4 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_5 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_6 { get; set; }

        [DataMember]
        public bool FLG_RPTA_INTERACCION { get; set; }

        [DataMember]
        public string URL_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string MULTIMEDIA_ENUNCIADO { get; set; }

        [DataMember]
        public string URL_AUDIO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public bool FLG_AUDIO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public string AUDIO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public int TIEMPO_LECTURA { get; set; }

        //[DataMember]
        // SE PASO A TABLA RAIZ
        //public string MULTIMEDIA_ENUNCIADO { get; set; }
        #endregion
    }
}
