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
    public partial class T_GENM_INSPECCION : BEPaginacion
    {
        [DataMember]
        public int ID_INSPECCION { get; set; }
        [DataMember]
        [Display(Name = "Observacion:")]
        public string OBSERVACION { get; set; }
        [DataMember]
        public int ID_ACTIVIDAD_DS { get; set; }
        [DataMember]
        [Display(Name = "Tipo Actividad")]
        [Required]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        public int ID_TIPO_LUGAR_DS { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inicio:")]
        public DateTime FECHA_INICIO { get; set; }
        [DataMember]
        [Display(Name = "Fecha Fin:")]
        public DateTime FECHA_FIN { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inspección:")]
        public DateTime FECHA_INSPECCION { get; set; }
        [DataMember]
        public int ID_LUGAR_INICIO { get; set; }
        [DataMember]
        public int ID_LUGAR_FIN { get; set; }
        [DataMember]
        public bool FLG_SATISFACTORIA { get; set; }
        [DataMember]
        public int ID_GIRO { get; set; }
        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }
        [DataMember]
        public int ID_HABILITACION { get; set; }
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
        [DataMember]
        public int ID_MATRICULA { get; set; }
        [DataMember]
        public bool FLG_VALIDAR { get; set; }
        [DataMember]
        [Display(Name = "DNI:")]
        [MaxLength(8, ErrorMessage = "El campo debe ser 8")]
        public string DNI { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public int ID_HELIPUERTO { get; set; }
        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }
        [DataMember]
        public string ID_PROVINCIA { get; set; }
        [DataMember]
        public string ID_DISTRITO { get; set; }
        [DataMember]
        public int ID_PAIS { get; set; }
        [DataMember]
        public int ID_CIUDAD { get; set; }
        [DataMember]
        public int ID_TIPO_LUGAR { get; set; }
        [DataMember]
        public int ID_PLAN_VIGILANCIA_DS { get; set; }
        [DataMember]
        public int ID_PLAN_VIGI_ANUAL_DS { get; set; }
        [DataMember]
        public int FLG_ASOCIADO { get; set; }
        
    }
}
