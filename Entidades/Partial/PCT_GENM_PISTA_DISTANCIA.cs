using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PISTA_DISTANCIA 
    {
        public T_GENM_PISTA_DISTANCIA() { }
        [DataMember]
        public string XID_PISTA_DISTANCIA { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
    }
}
