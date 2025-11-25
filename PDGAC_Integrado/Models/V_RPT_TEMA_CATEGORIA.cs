using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_TEMA_CATEGORIA
    {
        [Required(ErrorMessage = "El campo Categoría es obligatorio.")]
        public string XID_CATEGORIA_PVE { get; set; }

        public int ESTADO { get; set; }
    }
}