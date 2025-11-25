using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PDGAC_Integrado.Models
{
    public class V_CANCEL_ALL_RESERVA_EXAM_COMLING_PVE
    {
        [Required(ErrorMessage = "El campo Fecha Evaluacion es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Evaluación no corresponde con una fecha válida.")]
        public string XFECHA_EVALUACION { get; set; }

        [Contains(new[] { "5", "6" }, ErrorMessage = "El campo Estado Trámite es inválido.")]
        public int ID_ESTADO_TRAMITE_PVE { get; set; }

        [Required(ErrorMessage = "El campo Comentario es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Comentario debe ser menor que 4000 caracteres.")]
        public string COMENTARIO { get; set; }

        public bool FLG_ENVIO_CORREO { get; set; }
    }
}