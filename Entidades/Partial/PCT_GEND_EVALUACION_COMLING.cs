using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
   
    public partial class T_GEND_EVALUACION_COMLING
    {
        [DataMember]
        public string XID_EVALUACION_COMLING_PREG { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_PREGUNTA_EXAMEN_PVE { get; set; }

        [DataMember]
        public int ID_FORMATO_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string ENUNCIADO { get; set; }

        [DataMember]
        public int TOTAL_MOMENTOS { get; set; }
        [DataMember]
        public string URL_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_PARTE { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_SECCION { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_PREGUNTA { get; set; }

        [DataMember]
        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> List_Parte_Pregunta_Examen { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }
        [DataMember]
        public string XID_VERSION_EXAMEN_PVE { get; set; }
        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }


        [DataMember]
        public string CONFOR_CALIFI_LINGUISTICO { get; set; }

        [DataMember]
        public string CONFOR_CALIFI_OPERACIONAL { get; set; }

        [DataMember]
        public string DESC_TP_EVALUADOR { get; set; }

        [DataMember]
        public int ID_TIPO_EVALUADOR_PVE { get; set; }
    }
}
