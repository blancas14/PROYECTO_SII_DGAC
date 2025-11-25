using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_TEMA_RPAS_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public string COD_TEMA_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción no debe contener más de 300 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
