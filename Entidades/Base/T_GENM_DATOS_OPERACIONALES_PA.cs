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
    public partial class T_GENM_DATOS_OPERACIONALES_PA
    {
        [DataMember]
        public int ID_DATOS_OPERACIONALES_PA { get; set; }       

        [DataMember]
        [Display(Name = "Tripulación Minima")]
        [Required(ErrorMessage = "Debe Ingresar el campo tripulación minima")]
        public string TRIPULACION_MINIMA { get; set; }

        [DataMember]
        [Display(Name = "Nro. de Pasajeros Máximo")]
        [Required(ErrorMessage = "Debe Ingresar el campo Nro. de Pasajeros Máximo")]
        public int NRO_PASAJEROS_MAXIMO { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Carga Util")]
        [Required(ErrorMessage = "Debe Ingresar el campo Capacidad de Carga Util")]
        public string CAPACIDAD_CARGA_UTIL { get; set; }

        [DataMember]
        [Display(Name = "Número de Bodegas")]
        [Required(ErrorMessage = "Debe Ingresar el campo Número de Bodegas")]
        public string NRO_BODEGAS { get; set; }

        [DataMember]
        [Display(Name = "Capacidad de Carga de Bodega")]
        [Required(ErrorMessage = "Debe Ingresar el campo Capacidad de Carga de Bodega")]
        public string CAPACIDAD_CARGA_BODEGAS { get; set; }

        [DataMember]
        [Display(Name = "Capacidad Volumétrica de Bodega")]
        [Required(ErrorMessage = "Debe Ingresar el campo Capacidad Volumétrica de Bodega")]
        public string CAPACIDAD_VOLUMETRICA_BODEGAS { get; set; }

        [DataMember]
        [Display(Name = "Autonimia de Vuelo")]
        [Required(ErrorMessage = "Debe Ingresar el campo Autonimia de Vuelo")]
        public string AUTONOMIA_VUELO { get; set; }
        
        [DataMember]
        [Display(Name = "Consumo Horario de Combustible")]
        [Required(ErrorMessage = "Debe Ingresar el campo Consumo Horario de Combustible")]
        public string CONSUMO_HORARIO_COMBUSTIBLE { get; set; }

        [DataMember]
        [Display(Name = "Techo Maximo")]
        [Required(ErrorMessage = "Debe Ingresar el campo Techo Maximo")]
        public string TECHO_MAXIMO { get; set; }

        [DataMember]
        [Display(Name = "Techo Crucero")]
        [Required(ErrorMessage = "Debe Ingresar el campo Techo Crucero")]
        public string TECHO_CRUCERO { get; set; }

        [DataMember]
        [Display(Name = "Velocidad Maxima")]
        [Required(ErrorMessage = "Debe Ingresar el campo Velocidad Maxima")]
        public string VELOCIDAD_MAXIMA { get; set; }

        [DataMember]
        [Display(Name = "Velocidad Crucero")]
        [Required(ErrorMessage = "Debe Ingresar el campo Velocidad Crucero")]
        public string VELOCIDAD_CRUCERO { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_CAP_CARGA { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_CAP_CARGA_BO { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_CAP_VOL_BO { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_HORAS_VUELO { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_CONS_COMB { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_TECHO_MAX { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_TECHO_CRU { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_VEL_MAX { get; set; }
        [DataMember]
        public int ID_UNIDAD_MEDIDA_VEL_CRU { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
