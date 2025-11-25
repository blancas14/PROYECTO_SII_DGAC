using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_HPREVALIDAR_AERONAVE
    {
        public T_GEND_PV_HPREVALIDAR_AERONAVE() { }
        [DataMember]
        public string XID_PV_HPREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public string XID_PV_PREVALIDAR_AERONAVE { get; set; }
        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }
        [DataMember]
        public string FABRICANTE_PA { get; set; }
        [DataMember]
        public string XID_MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string MODELO_TIPO_AERONAVE_PA { get; set; }
        [DataMember]
        public string XID_SITUACION_AERONAVE { get; set; }
        [DataMember]
        public string SITUACION_AERONAVE { get; set; }
        [DataMember]
        public string XID_USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string USUARIO_SOLICITANTE { get; set; }
        [DataMember]
        public string XID_PV_ESTADO_PREVALIDACION { get; set; }
        [DataMember]
        public string ESTADO_PREVALIDACION { get; set; }     
    }
}
