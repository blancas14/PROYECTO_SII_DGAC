using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_PREVALIDAR_TRIPU : BEPaginacion
    {
        [DataMember]
        public int ID_PV_PREVALIDAR_TRIPU { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_PAIS_EMISION { get; set; }
        [DataMember]
        public int ID_LICENCIA { get; set; }
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Número de Licencia")]
        public string NUMERO_LICENCIA { get; set; }
        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }
        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
        [DataMember]  
        [Display(Name = "Nombres")]
        public string NOMBRE { get; set; }
        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }    
        [DataMember]
        public string VENCIMIENTO_GENERAL { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_APTO_MEDICO { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_COMP_LINGUI { get; set; }
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public bool FLG_DERIVADO { get; set; }
        [DataMember]
        public bool FLG_REVISADO_DGAC { get; set; }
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
