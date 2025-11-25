using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_RECEPCION_SUCESO_AEREO
    {
        [DataMember]
        [Encryption("ID_RECEPCION_SUCESO_AEREO")]
        public string XID_RECEPCION_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_SUCESO_AEREO")]
        public string XID_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_CARGO_OPERADOR")]
        public string XID_CARGO_OPERADOR { get; set; }

        [DataMember]
        public string CARGO_OPERADOR { get; set; }
    }
}
