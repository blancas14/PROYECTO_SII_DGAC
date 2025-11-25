using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades.Base
{
    [DataContract]
    [Serializable]
    public class T_GENM_PREGUNTA_EXAM_LNG
    {
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMLING_PVE { get; set; }

        [DataMember]
        public int ID_EVALUACION_COMLING_PREG { get; set; }

        [DataMember]
        public int NRO_PARTE_PREGUNTA { get; set; }

        [DataMember]
        public string URL_AUDIO_RPTA { get; set; }

        [DataMember]
        public string URL_AUDIO_RPTA_ROL { get; set; }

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
        public int TIEMPO_EMPLEADO { get; set; }

        [DataMember]
        public int NRO_PREGUNTA { get; set; }

        [DataMember]
        public int NRO_REPETICION_EMPLEADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
    }
}
