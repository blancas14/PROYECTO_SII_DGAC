using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class V_CALIFICACION_MODEL 
    {
         public T_GENM_VERSION_EXAMEN_PVE version {  get; set; }
         public T_GENM_EVALUACION_COMLING_PVE evaluacion { get; set; }
         public List<T_GEND_SECCION_RATING_FORM> ratingform { get; set; }
        public string XID_RATING_FORM_PVE { get; set; }
    }
}
