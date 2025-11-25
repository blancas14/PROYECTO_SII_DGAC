using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_MOT_AERO_IDEN_DIS_LI_PA
    {
        [DataMember]
        public int ID_MOT_AERO_IDEN_DIS_LI_PA { get; set; }
        [DataMember]
        public int ID_MOTOR_AERONAVE_PA { get; set; }
        [DataMember]
        public int ID_IDENT_DISCO_LIMITANTE_PA { get; set; }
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
