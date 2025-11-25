using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Models
{
    public class V_INTER_RATING_MODEL 
    {
        public List<T_GENM_COMENTARIO_INTER_RATING> comentarios { get; set; }
        public List<T_GENM_RESULTA_INTRA_RATING> IntraRating { get; set; }

    }
}
