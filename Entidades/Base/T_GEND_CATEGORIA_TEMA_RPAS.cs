using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_CATEGORIA_TEMA_RPAS : BEPaginacion
    {
        [DataMember]
        public int ID_CATEGORIA_TEMA_RPAS { get; set; }

        [DataMember]
        public int ID_CATEGORIA_RPAS_PVE { get; set; }

        [DataMember]
        public int ID_TEMA_RPAS_PVE { get; set; }

        [DataMember]
        public int CNT_PREGUNTA_CAT_TEMA { get; set; }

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
