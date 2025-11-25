using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_MARCADOR_ASISTENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción no debe contener más de 300 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Número es obligatorio.")]
        public int NUMERO { get; set; }

        [DataMember]
        [MaxLength(100, ErrorMessage = "El campo Dirección IP no debe contener más de 100 caracteres.")]
        public string DIRECCION_IP { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Puerto es obligatorio.")]
        public int PUERTO { get; set; }

        [DataMember]
        public string PASSWORD { get; set; }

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
