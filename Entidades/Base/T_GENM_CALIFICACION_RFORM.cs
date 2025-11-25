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
    public partial class T_GENM_CALIFICACION_RFORM

    {
        [DataMember]
        public int ID_CALIFICACION_RATING { get; set; }
        [DataMember]
        public string ID_FORMATO_PREGUNTA_PVE { get; set; }
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }
        [DataMember]
        public string ID_USUARIO_CALIFICADOR { get; set; }
        [DataMember]
        public int NRO_PREGUNTA { get; set; }
        [DataMember]
        public string COMENTARIO{ get; set; }

        [DataMember]
        public string ESTADO { get; set; }
        [DataMember]
        public List<T_GEND_RESPUESTA_CRITERIO_RT> Respuestas { get; set; }
        public List<T_GENM_CALIFICACION_SCORE_PT> ScoreParcial { get; set; }
        
    }
}
