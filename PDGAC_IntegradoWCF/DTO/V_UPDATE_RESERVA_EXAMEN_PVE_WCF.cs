using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using UtilFactoria;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_UPDATE_RESERVA_EXAMEN_PVE_WCF
    {
        [DataMember]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Trámite TUPA es obligatorio.")]
        public int ID_TRAMITE_TUPA { get; set; }

        [DataMember]
        [EnumDataType(typeof(EnumEstadoTramitePve), ErrorMessage = "El campo Estado Trámite es obligatorio.")]
        public EnumEstadoTramitePve ID_ESTADO_TRAMITE_PVE { get; set; }

        [DataMember]
        [MaxLength(100, ErrorMessage = "El campo Numero de Expediente no debe contener más de 100 caracteres.")]
        public string NRO_EXPEDIENTE { get; set; }
    }
}
