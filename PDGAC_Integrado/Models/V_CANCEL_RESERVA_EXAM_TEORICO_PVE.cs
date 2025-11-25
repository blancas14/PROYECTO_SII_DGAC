using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;

namespace PDGAC_Integrado.Models
{
    public class V_CANCEL_RESERVA_EXAM_TEORICO_PVE
    {
        [Required(ErrorMessage = "El campo Examen Teorico es obligatorio.")]
        public string XID_RESERVA_EXAMEN_PVE { get; set; }

        [Contains(new[] { "5", "6" }, ErrorMessage = "El campo Estado Trámite es inválido.")]
        public int ID_ESTADO_TRAMITE_PVE { get; set; }

        [Required(ErrorMessage = "El campo Comentario es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Comentario debe ser menor que 4000 caracteres.")]
        public string COMENTARIO { get; set; }

        public bool FLG_ENVIO_CORREO { get; set; }
    }
}