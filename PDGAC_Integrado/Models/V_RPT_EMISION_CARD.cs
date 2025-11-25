using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_EMISION_CARD
    {
        public string XID_TIPO_LICENCIA { get; set; }

        [Required(ErrorMessage = "El campo Fecha Emision Desde es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Emision Desde no corresponde con una fecha válida.")]
        public string XFECHA_EMISION_DESDE { get; set; }

        [Required(ErrorMessage = "El campo Fecha Emision Hasta es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Emision Hasta no corresponde con una fecha válida.")]
        public string XFECHA_EMISION_HASTA { get; set; }
    }
}