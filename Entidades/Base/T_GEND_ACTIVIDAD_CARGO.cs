using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_ACTIVIDAD_CARGO : BEPaginacion
    {
        [DataMember]
        public int ID_ACTIVIDAD_CARGO { get; set; }

        [DataMember]
        public int ID_CARGO_DGAC { get; set; }

        [DataMember]
        public int NRO_ACTIVIDAD { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Descripción no debe contener más de 4000 caracteres.")]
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
