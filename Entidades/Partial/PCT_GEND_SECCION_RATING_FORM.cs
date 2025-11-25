using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_SECCION_RATING_FORM
    {
        public T_GEND_SECCION_RATING_FORM()
        {
            XIDS_DIM_EVALUACION_PVE = new List<string>();
            XIDS_DIM_EVALUACION_PVE_2 = new List<string>();
            List_Dim_Rating_Form = new List<T_GEND_DIM_RATING_FORM>();
            List_Dim_Score_Rating = new List<T_GEND_DIM_SCORE_RATING>();
        }

        [DataMember]
        public string XID_SECCION_RATING_FORM { get; set; }

        [DataMember]
        public string XID_RATING_FORM_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public int NRO_SECCION { get; set; }

        [DataMember]
        public string DESC_ESTRUCTURA_PARTE_PVE { get; set; }

        [DataMember]
        [RequiredIf("FLG_PARTIAL_SCORE", true, ErrorMessage = "El campo Nombre Partial Score es obligatorio.")]
        public string NOMBRE_PARTIAL_SCORE { get; set; }

        [DataMember]
        public List<string> XIDS_DIM_EVALUACION_PVE { get; set; }

        [DataMember]
        public List<string> XIDS_DIM_EVALUACION_PVE_2 { get; set; }

        [DataMember]
        public List<T_GEND_DIM_RATING_FORM> List_Dim_Rating_Form { get; set; }

        [DataMember]
        public List<T_GEND_DIM_SCORE_RATING> List_Dim_Score_Rating { get; set; }
    }
}
