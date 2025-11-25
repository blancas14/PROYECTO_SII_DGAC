using Entidades.Helpers;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_PREGUNTA_RPAS_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_PREGUNTA_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_PREGUNTA_PVE { get; set; }

        [DataMember]
        public string COD_PREGUNTA_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Descripción no debe contener más de 4000 caracteres.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PREGUNTA_PVE", "1", ErrorMessage = "El campo Opción A es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Opción A no debe contener más de 4000 caracteres.")]
        public string OPCION_A { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PREGUNTA_PVE", "1", ErrorMessage = "El campo Opción B es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Opción B no debe contener más de 4000 caracteres.")]
        public string OPCION_B { get; set; }

        [DataMember]
        [RequiredIf("ID_TIPO_PREGUNTA_PVE", "1", ErrorMessage = "El campo Opción C es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Opción C no debe contener más de 4000 caracteres.")]
        public string OPCION_C { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Opción D no debe contener más de 4000 caracteres.")]
        public string OPCION_D { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Respuesta es obligatorio.")]
        public string RPTA_CORRECTA { get; set; }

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

