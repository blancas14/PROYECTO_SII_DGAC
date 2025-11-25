using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_LOGIN_USUARIO_PA_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Login es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Login no debe contener más de 100 caracteres.")]
        [RegularExpression("^[a-zA-Z0-9]*$", ErrorMessage = "El campo Login solo puede contener letras y números.")]
        public string LOGIN { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Constraseña es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo Constraseña no debe contener más de 100 caracteres.")]
        public string PASSWORD { get; set; }
    }
}