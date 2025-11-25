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
    public partial class T_GENM_PARTE_MOTOR_PA: BEPaginacion
    {
        [DataMember]
        public int ID_PARTE_MOTOR_PA { get; set; }
        [DataMember]
        public int ITEM { get; set; }
        [DataMember]
        public int ID_MOTOR_AERONAVE_PA { get; set; }        
        [DataMember]
        public int CONTREGISTRO { get; set; }
        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Situación Aeronave")]
        public int ID_TIPO_SITUACION { get; set; }
        [DataMember]
        [Display(Name = "Activo?")]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Información")]
        public DateTime FECHA_INFORMACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha T.U.R.M.")]
        public string HORA_FECHA_TURM { get; set; }
        [DataMember]
        [Display(Name = "Total Gen. Anterior")]
        public int HORA_TOTAL_ANTERIOR_HORA { get; set; }
        [DataMember]
        public int HORA_TOTAL_ANTERIOR_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Horas en el Mes")]
        public int HORA_MES_HORA { get; set; }
        [DataMember]
        public int HORA_MES_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Total Acum.")]
        public int HORA_ACUMULADO_HORA { get; set; }
        [DataMember]
        public int HORA_ACUMULADO_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Límite Overh.")]
        public int HORA_LIMITE_OH_HORA { get; set; }
        [DataMember]
        public int HORA_LIMITE_OH_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Desde Ult. Overhaul")]
        public int HORA_ULTIMO_OH_HORA { get; set; }
        [DataMember]
        public int HORA_ULTIMO_OH_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Disp. para Operar")]
        public int HORA_OPERACION_HORA { get; set; }
        [DataMember]
        public int HORA_OPERACION_MINUTO { get; set; }
        [DataMember]
        [Display(Name = "Observación")]
        public string HORA_OBSERVACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha C.U.R.M.")]
        public string CICLO_FECHA_TURM { get; set; }

        [DataMember]
        [Display(Name = "Total Gen. Anterior")]
        public int CICLO_TOTAL_ANTERIOR { get; set; }
        [DataMember]
        [Display(Name = "Ciclos en el Mes")]
        public int CICLO_HORA_MES { get; set; }
        [DataMember]
        [Display(Name = "Total Acum.")]
        public int CICLO_TOTAL_ACUMULADO { get; set; }
        [DataMember]
        [Display(Name = "Límite Overh.")]
        public int CICLO_LIMITE_OH { get; set; }
        [DataMember]
        [Display(Name = "Desde Ult. Overhaul")]
        public int CICLO_ULTIMO_OH { get; set; }
        [DataMember]
        [Display(Name = "Disp. para operar")]
        public int CICLO_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Observación")]
        public string CICLO_OBSERVACION { get; set; }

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
