using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_VALIDATE_USUARIO_PA_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Documento es obligatorio.")]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Numero de Documento es obligatorio.")]
        public string NUMERO_DOCUMENTO { get; set; }
    }
}