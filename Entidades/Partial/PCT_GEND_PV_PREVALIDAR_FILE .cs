using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_PREVALIDAR_FILE
    {
        
        public T_GEND_PV_PREVALIDAR_FILE() { }
        [DataMember]
        public string XID_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        public int ID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public string XID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public string TIPO_ADJUNTO_ESP { get; set; }
        [DataMember]
        public string TIPO_ADJUNTO_ENG { get; set; }
        [DataMember]
        public string TXT_TIPO_ADJUNTO_ESP { get; set; }
        [DataMember]
        public string TXT_TIPO_ADJUNTO_ENG { get; set; }
        [DataMember]
        [Display(Name = "Emision:")]
        public string FECHA_EMISION { get; set; }
        [DataMember]
        [Display(Name = "Vencimiento:")]
        public string FECHA_VENCIMIENTO { get; set; }
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public string XID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        [Display(Name = "Estado:")]
        public string ESTADO_PREVALIDACION_ESP { get; set; }
        [DataMember]
        [Display(Name = "Status:")]
        public string ESTADO_PREVALIDACION_ENG { get; set; }
        [DataMember]
        [Display(Name = "Observaciones:")]
        public string OBSERVACION { get; set; }
        [DataMember]
        public bool FLG_FINALIZADO { get; set; }
        [DataMember]
        public bool FLG_APROBADO { get; set; }
        [DataMember]
        public bool FLG_VENCIDO{ get; set; }
        [DataMember]
        public string USUARIO_REG { get; set; }
        [DataMember]
        public string STR_FEC_REG { get; set; }
        [DataMember]
        [Display(Name = "Revisado por:")]
        public int USUARIO_REV_DGAC { get; set; }
    }
}
