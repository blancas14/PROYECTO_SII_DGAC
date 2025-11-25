using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_PREVALIDAR_OPSPECS : BEPaginacion
    {
        [DataMember]
        public int ID_PV_PREVALIDAR_OPSPECS { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_TIT_HAB { get; set; }
        [DataMember]
        public int ID_PAIS_EMISION { get; set; }
        [DataMember]
        public int ID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Operación")]
        public string TIPO_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public string TIPO_AERONAVE { get; set; }
        [DataMember]
        [Display(Name = "Matrícula")]
        public string MATRICULA { get; set; }
        [DataMember]
        [Display(Name = "Área de Operación")]
        public string AREA_OPERACION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de emisión")]
        public string FECHA_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Fecha de vencimiento")]
        public string FECHA_VENCIMIENTO { get; set; }          
        [DataMember]
        public int ID_PV_PREVALIDAR_FILE { get; set; }           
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
