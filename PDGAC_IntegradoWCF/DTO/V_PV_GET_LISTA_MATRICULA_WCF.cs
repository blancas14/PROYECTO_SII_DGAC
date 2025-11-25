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
    public class V_PV_GET_LISTA_MATRICULA_WCF : IValidatableObject
    {
        [DataMember]
        [Required(ErrorMessage = "El campo ID Modelo Tipo Aeronave es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Modelo Tipo Aeronave es inválido.")]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Usuario SIIDGAC es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Usuario SIIDGAC no debe contener más de 50 caracteres.")]
        [ValidRegistration(ErrorMessage = "El campo Usuario SIIDGAC tiene un formato incorrecto.")]
        public string USUARIO_SIIDGAC { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Inicio del permiso es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha de Inicio del permiso no corresponde con una fecha válida.")]
        public string FECHA_PERMISO_INICIO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Termino del permiso es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha de Termino del permiso no corresponde con una fecha válida.")]
        public string FECHA_PERMISO_FIN { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validationResults = new List<ValidationResult>();

            DateTime fechaInicio;
            DateTime fechaFin;

            bool parsedInicio = DateTime.TryParseExact(FECHA_PERMISO_INICIO, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaInicio);
            bool parsedFin = DateTime.TryParseExact(FECHA_PERMISO_FIN, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaFin);

            var oneYearDifference = fechaInicio.AddYears(1);
            if (fechaFin > oneYearDifference)
                validationResults.Add(new ValidationResult("La diferencia entre la Fecha de Inicio del permiso y la Fecha de Término no debe exceder un año."));

            if (fechaFin < fechaInicio)
                validationResults.Add(new ValidationResult("La Fecha de Término no puede ser más próxima que la Fecha de Inicio."));

            return validationResults;
        }
    }
}
