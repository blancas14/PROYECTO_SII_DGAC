using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PISTA_CARACTERISTICA
    {
        public T_GENM_PISTA_CARACTERISTICA() { }

        [DataMember]
        public string XID_PISTA_CARACTERISTICA { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
    }
}
