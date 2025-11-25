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
    public partial class T_GENM_RESULTA_INTRA_RATING
    {
        [DataMember]
        public int ID_RESULT_INTRA_RATING { get; set; }
        [DataMember]
        public string ID_EVALUACION_COMLING_PVE { get; set; }
        [DataMember]
        public string ID_DIM_RATING_FORM  { get; set; }
        [DataMember]
        public string ID_DIM_RATING_SCORE { get; set; }
        [DataMember]
        public string ID_CONFIDENCE_SCORE { get; set; }
        [DataMember]
        public string ID_USUARIO_CALIFICADOR  { get; set; }
        [DataMember]
        public string DESCRIPCION_CONFI { get; set; }
        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
        [DataMember]
        public string DESC_TIPO_EVALUADOR_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_EVALUADOR_PVE { get; set; }
    }
}
