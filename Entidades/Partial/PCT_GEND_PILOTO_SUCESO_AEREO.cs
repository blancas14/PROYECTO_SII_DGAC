using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PILOTO_SUCESO_AEREO
    {
        [DataMember]
        [Encryption("ID_PILOTO_SUCESO_AEREO")]
        public string XID_PILOTO_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_SUCESO_AEREO")]
        public string XID_SUCESO_AEREO { get; set; }

        [DataMember]
        [Encryption("ID_LICENCIA")]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        [Encryption("ID_NACIONALIDAD")]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string TIPO_LICENCIA { get; set; }

        [DataMember]
        public string NACIONALIDAD { get; set; }
    }
}
