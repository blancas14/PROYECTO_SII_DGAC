using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_PV_MOT_VUE_X_PER_AMB : BEPaginacion
    {
        [DataMember]
        public int ID_PV_MOT_VUE_X_PER_AMB { get; set; }
        [DataMember]
        public int ID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public int ID_PV_MOTIVO_VUELO { get; set; }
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
