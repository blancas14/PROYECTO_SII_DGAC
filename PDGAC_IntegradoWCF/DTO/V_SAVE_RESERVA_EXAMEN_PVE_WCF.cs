using Entidades.Helpers;
using PDGAC_IntegradoWCF.Filters;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_SAVE_RESERVA_EXAMEN_PVE_WCF : IValidatableObject
    {
        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Tramite TUPA es obligatorio.")]
        public int ID_TRAMITE_TUPA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Postulante es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo Postulante es inválido.")]
        public string XID_USUARIO_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Turno de Examen es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo Turno de Examen es inválido.")]
        public string XID_TURNO_EXAMEN_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Evaluación es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo Evaluación es inválido.")]
        public string XID_EVALUACION_PVE { get; set; }

        [DataMember]
        [EncryptedString(ErrorMessage = "El campo Escuela Aeronáutica es inválido.")]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [EncryptedString(ErrorMessage = "El campo Tipo de Licencia es inválido.")]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Evaluación es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Evaluación no corresponde con una fecha válida.")]
        public string XFECHA_EVALUACION { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validationResults = new List<ValidationResult>();
            
            DateTime dateValue;
            bool parsed = DateTime.TryParseExact(XFECHA_EVALUACION, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue);

            var daysDifference = DateTime.Now.DayOfWeek < DayOfWeek.Wednesday ? 3 : 5;

            if (dateValue.DayOfWeek == DayOfWeek.Saturday || dateValue.DayOfWeek == DayOfWeek.Sunday)
            {
                validationResults.Add(new ValidationResult("El campo Fecha Evaluación no válido porque cae en fin de semana."));
            }
            else if (dateValue < DateTime.Now.Date.AddDays(daysDifference))
            {
                validationResults.Add(new ValidationResult("El campo Fecha Evaluación debe ser mayor a 3 días hábiles a partir de hoy."));
            }

            return validationResults;
        }
    }
}
