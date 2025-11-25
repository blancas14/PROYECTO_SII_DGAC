using Entidades.Helpers;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_START_TRANSACCION_RPAS_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Persona es obligatorio.")]
        [Contains(new[] { 1, 2 }, ErrorMessage = "El campo Tipo de Persona es inválido.")]
        public int ID_TIPO_PERSONA_STD { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Documento es obligatorio.")]
        [Contains(new[] { "1", "2", "3", "4" }, ErrorMessage = "El campo Tipo de Documento es inválido.")]
        public string ID_TIPO_DOCUMENTO_STD { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PERSONA_STD", 2, ErrorMessage = "El campo RUC de la Empresa es obligatorio.")]
        [MaxLength(11, ErrorMessage = "El campo RUC de la Empresa no debe contener más de 11 caracteres.")]
        public string RUC { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PERSONA_STD", 2, ErrorMessage = "El campo Razón Social es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Razón Social no debe contener más de 200 caracteres.")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PERSONA_STD", 2, ErrorMessage = "El campo Dirección de la Empresa es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Dirección de la Empresa no debe contener más de 200 caracteres.")]
        public string DIRECCION_EMPRESA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Número de Documento es obligatorio.")]
        [MaxLength(15, ErrorMessage = "El campo Número de Documento no debe contener más de 15 caracteres.")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Nombres no debe contener más de 200 caracteres.")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Apellido Paterno es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Apellido Paterno no debe contener más de 200 caracteres.")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [MaxLength(200, ErrorMessage = "El campo Apellido Materno no debe contener más de 200 caracteres.")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Dirección es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Dirección no debe contener más de 200 caracteres.")]
        public string DIRECCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El campo Teléfono no debe contener más de 20 caracteres.")]
        public string TELEFONO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Correo electrónico es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Correo electrónico no debe contener más de 200 caracteres.")]
        public string CORREO { get; set; }
    }
}