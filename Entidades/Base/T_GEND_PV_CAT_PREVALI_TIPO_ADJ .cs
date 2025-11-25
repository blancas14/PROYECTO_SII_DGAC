using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_CAT_PREVALI_TIPO_ADJ : BEPaginacion
    {
        [DataMember]
        public int ID_PV_CAT_PREVALI_TIPO_ADJ { get; set; }
        [DataMember]
        public int ID_PV_CATEGORIA_PREVALIDAR { get; set; }
        [DataMember]
        public int ID_PV_TIPO_ADJUNTO { get; set; }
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
