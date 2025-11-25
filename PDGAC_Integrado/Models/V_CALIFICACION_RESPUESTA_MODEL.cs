using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class V_CALIFICACION_RESPUESTA_MODEL
    {
        public int ID_FORMATO_PREGUNTA_PVE { get; set; }
        public int ID_EVALUACION_COMLING_PVE { get; set; }
        public string ID_USUARIO_CALIFICADOR { get; set; }
        public int NRO_PREGUNTA { get; set; }
        public List<T_GEND_RESPUESTA_CRITERIO_DTO> Respuestas { get; set; }
    }
    public class T_GEND_RESPUESTA_CRITERIO_DTO
    {
      
        public string DESC_MES { get; set; }     
        public int ID_DIM_RATING_FORM { get; set; }      
        public int ID_CRITERIO_RATING_FORM { get; set; }      
        public string TIPO_CONTROL { get; set; }    
        public string VALOR_RESPUESTA { get; set; }   
        public string COMENTARIO { get; set; }
    }
}
