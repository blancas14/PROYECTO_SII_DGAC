using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_ACTIVIDAD_INFORME : BEPaginacion
    {
        [DataMember]
        public int ID_ACTIVIDAD_INFORME { get; set; }

        [DataMember]
        public int ID_INFORME_OACI { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public int ID_EST_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public int ID_EVIDENCIA_OACI { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Actividad es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Actividad no debe contener más de 4000 caracteres.")]
        public string ACTIVIDAD { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Entregable es obligatorio.")]
        public string ENTREGABLE { get; set; }

        [DataMember]
        public DateTime FECHA_PROGRAMA_INICIO { get; set; }

        [DataMember]
        public DateTime FECHA_PROGRAMA_FINAL { get; set; }

        [DataMember]
        public DateTime FECHA_CUMPLIDO { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Evidencia no debe contener más de 4000 caracteres.")]
        public string EVIDENCIA { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Comentario no debe contener más de 4000 caracteres.")]
        public string COMENTARIO { get; set; }

        [DataMember]
        [MaxLength(4000, ErrorMessage = "El campo Observacion no debe contener más de 4000 caracteres.")]
        public string OBS_JEFE { get; set; }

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
