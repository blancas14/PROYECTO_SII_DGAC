using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace PDGAC_Integrado.Models
{
    public class V_RPT_CONSULTAS_2
    {
        [Required(ErrorMessage = "El campo Categoría es obligatorio.")]
        public string XID_CATEGORIA_PVE { get; set; }

        [Required(ErrorMessage = "El campo Fecha Desde es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El campo Fecha Desde debe ser un tipo de cadena o matriz con una longitud máxima de '10'.")]
        [RegularExpression("(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$", ErrorMessage = "El campo Fecha Desde no es una fecha válida.")]
        public string XFECHA_DESDE { get; set; }

        [Required(ErrorMessage = "El campo Fecha Hasta es obligatorio.")]
        [MaxLength(10, ErrorMessage = "El campo Fecha Hasta debe ser un tipo de cadena o matriz con una longitud máxima de '10'.")]
        [RegularExpression("(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$", ErrorMessage = "El campo Fecha Hasta no es una fecha válida.")]
        public string XFECHA_HASTA { get; set; }

        public bool FLG_RPT_CONSULTAS_2 { get; set; }
    }
}