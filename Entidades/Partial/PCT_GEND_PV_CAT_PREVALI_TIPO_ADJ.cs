using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_PV_CAT_PREVALI_TIPO_ADJ
    {
        public T_GEND_PV_CAT_PREVALI_TIPO_ADJ() { }
        [DataMember]
        public string XID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public string XID_PV_CATEGORIA_PREVALIDAR { get; set; }
        [DataMember]
        public string CATEGORIA_PREVALIDAR_ESP { get; set; }
        [DataMember]
        public string CATEGORIA_PREVALIDAR_ENG { get; set; }
        [DataMember]
        public string XID_PV_TIPO_ADJUNTO { get; set; }     
        [DataMember]
        public string TIPO_ADJUNTO_ESP { get; set; }
        [DataMember]
        public string TIPO_ADJUNTO_ENG { get; set; }
    }
}
