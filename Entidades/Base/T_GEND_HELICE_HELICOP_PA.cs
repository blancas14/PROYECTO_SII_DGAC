using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_HELICE_HELICOP_PA
    {
        [DataMember]
        public int ID_HELICE_HELICOP_PA { get; set; }
        [DataMember]
        public int ID_POS_HELICE_HELICOP_PA { get; set; }
        [DataMember]
        public int ID_HELICOPTERO_PA { get; set; }
        [DataMember]
        public int CONTADOR { get; set; }
        [DataMember]
        public int NRO_PALAS { get; set; }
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
