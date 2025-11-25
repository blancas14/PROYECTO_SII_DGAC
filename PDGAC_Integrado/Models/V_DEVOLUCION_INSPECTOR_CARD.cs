using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_DEVOLUCION_INSPECTOR_CARD
    {
        public string XID_INSPECTOR_CARD { get; set; }

        public int COD_INSPECTOR_CARD { get; set; }

        public string NOMBRE_COMPLETO { get; set; }

        [Required(ErrorMessage = "El campo Firma Devolución es obligatorio.")]
        public string XURL_FIRMA_DEVOLUCION { get; set; }
    }
}