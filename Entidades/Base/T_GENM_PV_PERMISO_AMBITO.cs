using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_PV_PERMISO_AMBITO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_PERMISO_AMBITO { get; set; }
        [DataMember]
        public int ID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public int ID_PV_TIPO_AMBITO { get; set; }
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
