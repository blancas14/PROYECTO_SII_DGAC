using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_HPREVALIDAR_AERONAVE
    {
        [DataMember]
        public int ID_PV_HPREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public int ID_FABRICANTE_PA { get; set; }
        [DataMember]
        public int ID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        [Display(Name = "Matrícula")]
        public string MATRICULA { get; set; }
        [DataMember]
        public string VENCIMIENTO_GENERAL { get; set; }
        [DataMember]
        public string VENCIMIENTO_SEGURO { get; set; }
        [DataMember]
        public string VENCIMIENTO_CERTI_MATRICULA { get; set; }
        [DataMember]
        public string VENCIMIENTO_CERTI_AERONAV { get; set; }
        [DataMember]
        public int ID_SITUACION_AERONAVE { get; set; }
        [DataMember]
        public int ID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public int ID_PV_ESTADO_PREVALIDACION { get; set; }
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
