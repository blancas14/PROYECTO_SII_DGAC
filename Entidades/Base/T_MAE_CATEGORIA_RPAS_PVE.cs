using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_CATEGORIA_RPAS_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public string COD_CATEGORIA_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción no debe contener más de 300 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Anotación no debe contener más de 4000 caracteres.")]
        public string ANOTACION { get; set; }

        [DataMember]
        public int TIEMPO_TOTAL { get; set; }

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
