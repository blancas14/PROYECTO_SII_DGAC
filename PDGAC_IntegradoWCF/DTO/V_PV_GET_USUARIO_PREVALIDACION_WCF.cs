using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_PV_GET_USUARIO_PREVALIDACION_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Usuario SIIDGAC es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Usuario SIIDGAC no debe contener más de 50 caracteres.")]
        [ValidRegistration(ErrorMessage = "El campo Usuario SIIDGAC tiene un formato incorrecto.")]
        public string USUARIO_SIIDGAC { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Idioma es obligatorio.")]
        [MaxLength(2, ErrorMessage = "El campo Idioma no debe contener más de 2 caracteres.")]
        public string IDIOMA { get; set; }
    }
}
