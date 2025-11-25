using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PASAJERO_PERTUBADOR
    {
        [DataMember]
        public string XID_PASAJERO_PERTUBADOR { get; set; }

        [DataMember]
        public string XID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        public string DESC_GENERO { get; set; }

        [DataMember]
        public string XFECHA_NACIMIENTO { get; set; }
    }
}
