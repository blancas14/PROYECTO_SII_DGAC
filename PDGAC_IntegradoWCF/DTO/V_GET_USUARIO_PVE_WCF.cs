using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_GET_USUARIO_PVE_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Documento TUPA es obligatorio.")]
        [Contains(new[] { "00001", "00002", "00003", "00105", "00006" }, ErrorMessage = "El campo Documento TUPA es inválido.")]
        public string ID_DOCUMENTO_TUPA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Número de Documento es obligatorio.")]
        [MaxLength(15, ErrorMessage = "El campo Número de Documento no debe contener más de 15 caracteres.")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Apellido Paterno es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Apellido Paterno no debe contener más de 100 caracteres.")]
        [ValidName(ErrorMessage = "El formato del campo Apellido Paterno es inválido.")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [MaxLength(100, ErrorMessage = "El campo Apellido Materno no debe contener más de 100 caracteres.")]
        [ValidName(ErrorMessage = "El formato del campo Apellido Materno es inválido.")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Numero Documento no debe contener más de 100 caracteres.")]
        [ValidName(ErrorMessage = "El formato del campo Nombres es inválido.")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Correo es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Correo no debe contener más de 100 caracteres.")]
        [EmailAddress(ErrorMessage = "El campo Correo debe ser una dirección de correo válida.")]
        public string CORREO { get; set; }
    }
}
