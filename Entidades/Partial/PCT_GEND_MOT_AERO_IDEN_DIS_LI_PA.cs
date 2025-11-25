using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_MOT_AERO_IDEN_DIS_LI_PA
    {
        [DataMember]
        public string XMOT_AERO_IDEN_DIS_LI_PA { get; set; }
        [DataMember]
        public string XMOTOR_AERONAVE_PA { get; set; }
        [DataMember]
        public string XIDENT_DISCO_LIMITANTE_PA { get; set; }
    }
}
