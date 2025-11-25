using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    [Serializable]
    public class V_END_TRANSACCION_RPAS_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Transaction es obligatorio.")]
        public string ID_TRANSACCION_STD { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Solicitud es obligatorio.")]
        public string P_SOLICITUD { get; set; }
    }
}