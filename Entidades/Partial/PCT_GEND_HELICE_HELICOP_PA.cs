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
        public string XHELICE_HELICOP_PA { get; set; }
        [DataMember]
        public string XPOS_HELICE_HELICOP_PA { get; set; }
        [DataMember]
        public string XHELICOPTERO_PA { get; set; }
        [DataMember]
        public string DETALLE { get; set; }
        [DataMember]
        public string DETALLE_ESTADO { get; set; }
        [DataMember]
        public string DETALLE_POSICION { get; set; }
    }
}
