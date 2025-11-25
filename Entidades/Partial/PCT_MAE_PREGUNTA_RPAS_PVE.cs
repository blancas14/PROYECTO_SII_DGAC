using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_PREGUNTA_RPAS_PVE
    {
        [DataMember]
        public string XID_PREGUNTA_RPAS_PVE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Tema es obligatorio.")]
        public string XID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public string DESC_TIPO_PREGUNTA_PVE { get; set; }
    }
}
