using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class V_EvaluacionRespuestaViewModel 
    {

        public T_GEND_EVALUACION_COMLING EVALUACION { get; set; }
        public T_GENM_PREGUNTA_EXAM_LNG RESPUESTA { get; set; }
        public List<T_GEND_SECCION_RATING_FORM> ratingform { get; set; }
        public List<T_MAE_DIM_EVALUACION_PVE> dimenciones { get; set; }
        public string XID_EVALUACION_COMLING_PVE { get; set; }
        public string XID_ESTRUCTURA_EXAMEN_PVE { get; set; }
        public string XID_VERSION_EXAMEN_PVE { get; set; }
        public string XID_RATING_FORM_PVE { get; set; }


    }
}
