using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_AERONAVE_PA : BEPaginacion
    {
        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public int ID_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public int ID_ESTADO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Modelo de Aeronave")]
        public int ID_MODELO_PA { get; set; }
        [DataMember]
        [Display(Name = "Fabricante")]
        public int ID_FABRICANTE_PA { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Servicio")]
        public int ID_TIPO_SERVICIO_PA { get; set; }
        [DataMember]
        public int ID_TANQUES_PA { get; set; }
        [DataMember]
        public int ID_EQUIPO_AVIONICA_PA { get; set; }
        [DataMember]
        public int ID_DATOS_OPERACIONALES_PA { get; set; }
        [DataMember]
        public int ID_SOLICITUD_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Matrícula")]
        [Required(ErrorMessage = "Debe ingresar la matricula")]
        [MaxLength(50, ErrorMessage = "El campo matricula no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo descrición debe ser mayor a 3 caracteres")]
        public string MATRICULA { get; set; } 

        [DataMember]
        [Display(Name = "Número de Serie")]
        [Required(ErrorMessage = "Debe ingresar el numero de serie")]
        [MaxLength(50, ErrorMessage = "El campo numero de serie no debe exceder 50 caracteres")]
        [MinLength(3, ErrorMessage = "El campo numero de serie debe ser mayor a 3 caracteres")]
        public string NUMERO_SERIE { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Fabricación")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/dd/yyyy}")]
        [Required(ErrorMessage = "Debe ingresar la fecha de fabricación")]
        public DateTime FECHA_FABRICACION { get; set; }
        public DateTime VIGENCIA_MATRICULA { get; set; }
        public DateTime VIGENCIA_CERTI_AERONAV { get; set; }
        [DataMember]
        [Display(Name = "Horas Totales Aeronave (HH : MM)")]
        [Required(ErrorMessage = "Debe ingresar las horas de vuelo de la aeronave")]
        public string HORAS_AERONAVE { get; set; }
        [DataMember]
        [Display(Name = "Ciclos Totales Aeronave")]
        [Required(ErrorMessage = "Debe ingresar los ciclos de la aeronave")]
        public string CICLOS_AERONAVE { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inscripcion")]
        public DateTime FECHA_INSCRIPCION { get; set; }
        [DataMember]
        [Display(Name = "Fecha Información")]
        public DateTime FECHA_INFORMACION { get; set; }
        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int HORAS_VUELO { get; set; }
        [DataMember]
        public int MINUTOS_VUELO { get; set; }
        [DataMember]
        public int CICLOS_VUELO { get; set; }

        [Display(Name = "Fecha TURM")]
        public DateTime FECHA_TURNM { get; set; }
        [Display(Name = "TBO (HH:MM)")]
        public int TBO_HORA { get; set; }
        public int TBO_MINUTO { get; set; }
        [Display(Name = "TSO (HH:MM)")]
        public int TSO_HORA { get; set; }
        public int TSO_MINUTO { get; set; }
        [Display(Name = "Remanente OH (HH:MM)")]
        public int REMANENTE_TOH_HORA { get; set; }
        public int REMANENTE_TOH_MINUTO { get; set; }

        [Display(Name = "Fecha CURM")]
        public DateTime FECHA_CURM { get; set; }
        [Display(Name = "CBO")]
        public int CBO_HORA { get; set; }
        [Display(Name = "CSO")]
        public int CSO_HORA { get; set; }
        [Display(Name = "Remanente OH")]
        public int REMANENTE_COH_HORA { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

        public string XID_PAIS { get; set; }
        public string XID_AERODROMO { get; set; }
        

    }
}
