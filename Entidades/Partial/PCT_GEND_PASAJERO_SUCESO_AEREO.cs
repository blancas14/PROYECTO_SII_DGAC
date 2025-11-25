using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PASAJERO_SUCESO_AEREO
    {
        [DataMember]
        [Encryption("ID_PASAJERO_SUCESO_AEREO")]
        public string XID_PASAJERO_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_SUCESO_AEREO")]
        public string XID_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_NACIONALIDAD")]
        public string XID_NACIONALIDAD { get; set; }
    }
}
