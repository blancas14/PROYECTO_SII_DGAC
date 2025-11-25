using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_MAE_MODELO_RPAS : BEPaginacion
    {
        [DataMember]
        public int ID_MODELO_RPAS { get; set; }

        [DataMember]
        public int ID_MARCA_RPAS { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Modelo es obligatorio.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Cantidad de motores es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Cantidad de motores debe ser al menos 1.")]
        public int CANT_MOTOR { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Frecuencia de control (GHz) de control es obligatorio.")]
        public string FRECUENCIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Masa (peso) máxima de despegue (Kg) es obligatorio.")]
        public string PESO_MAX_DESPEGUE { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Autonomía (minutos) es obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "El campo Autonomía (minutos) debe ser al menos 1.")]
        public int MIN_AUTONOMIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Manual de operación del RPAS es obligatorio.")]
        public string NOM_MAN_OPERACION { get; set; }

        [DataMember]
        public string URL_MAN_OPERACION { get; set; }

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
