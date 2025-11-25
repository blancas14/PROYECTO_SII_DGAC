using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_INSERT_USUARIO_PA_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre Completo es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Nombre Completo no debe contener más de 100 caracteres.")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Documento es obligatorio.")]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Numero de Documento es obligatorio.")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Nacimiento es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha de Nacimiento no corresponde con una fecha válida.")]
        public string XFECHA_NACIMIENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Licencia es obligatorio.")]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Número de Licencia es obligatorio.")]
        [MaxLength(20, ErrorMessage = "El campo Número de Licencia no debe contener más de 20 caracteres.")]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Expedición es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha de Expedición no corresponde con una fecha válida.")]
        public string XFECHA_EXPEDICION { get; set; }
        
        [DataMember]
        [Required(ErrorMessage = "El campo Correo es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Correo no debe contener más de 100 caracteres.")]
        [EmailAddress(ErrorMessage = "El campo Correo debe ser una dirección de correo válida.")]
        public string CORREO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Contraseña es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Contraseña no debe contener más de 100 caracteres.")]
        public string PASSWORD { get; set; }
    }
}