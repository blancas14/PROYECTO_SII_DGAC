using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_PV_DERIVACION_PREVALID : BEPaginacion
    {
        [DataMember]
        public int ID_PV_DERIVACION_PREVALID { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_REV_ITEM { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_USUARIO_ORIGEN { get; set; }
        [DataMember]
        public int ID_PV_AREA_EVALUACION { get; set; }
        [DataMember]
        public int ID_USUARIO_DESTINO { get; set; }
        [DataMember]
        public int ID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_FILE { get; set; }
        [DataMember]
        [Display(Name = "Observación:")]
        public string OBSERVACION_DERIVACION { get; set; }
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public bool FLG_VISTO { get; set; }
        [DataMember]
        public DateTime FEC_RECEPCION { get; set; }
        [DataMember]
        public bool FLG_ATENDIDO { get; set; }
        [DataMember]
        [Display(Name = "Observación:")]
        public string OBSERVACION_RESPUESTA { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Respuesta:")]
        public DateTime FEC_RESPUESTA { get; set; }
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
