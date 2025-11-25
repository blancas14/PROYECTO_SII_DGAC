using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_PREVALIDAR_AERONAVE : BEPaginacion
    {
        [DataMember]
        public int ID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_OPSPECS { get; set; }
        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }
        [DataMember]
        public int ID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Matrícula:")]
        public string MATRICULA { get; set; }
        [DataMember]
        [Display(Name = "Peso básico vacío:")]
        public string PESO_BASICO_VACIO { get; set; }
        [DataMember]
        public string VENCIMIENTO_GENERAL { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_SEGURO { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_CERTI_MATRICULA { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento")]
        public string VENCIMIENTO_CERTI_AERONAV { get; set; }
        [DataMember]
        public int ID_SITUACION_AERONAVE { get; set; }       
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public int CANTIDAD_ADJUNTOS { get; set; }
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
