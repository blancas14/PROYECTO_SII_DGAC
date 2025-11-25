using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_TRAMITE_LICENCIA
    {
        public int ID_TIPO_TRAMITE_LICENCIA { get; set; }

        [Required(ErrorMessage = "El campo Fecha Entrega Desde es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Entrega Desde no corresponde con una fecha válida.")]
        public string XFECHA_ENTREGA_DESDE { get; set; }

        [Required(ErrorMessage = "El campo Fecha Entrega Hasta es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Entrega Hasta no corresponde con una fecha válida.")]
        public string XFECHA_ENTREGA_HASTA { get; set; }
    }
}