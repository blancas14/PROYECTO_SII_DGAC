using PDGAC_IntegradoWCF.Filters;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace PDGAC_IntegradoWCF.DTO
{
    [DataContract]
    public class V_PV_GET_MOT_VUE_X_PER_AMB_WCF
    {
        [DataMember]
        [Required(ErrorMessage = "El campo ID Motivo de Vuelo x Ambito de de Permiso es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Motivo de Vuelo x Ambito de de Permiso es inválido.")]
        public string XID_PV_PERMISO_AMBITO { get; set; }
    }
}
