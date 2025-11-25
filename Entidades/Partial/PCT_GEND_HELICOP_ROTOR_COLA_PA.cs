using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HELICOP_ROTOR_COLA_PA
    {
        [DataMember]
        public string XHELICOP_ROTOR_COLA_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XPOS_HC_ROTOR_COLA_PA { get; set; }
    }
}
