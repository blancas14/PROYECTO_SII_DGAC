using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_SERVICIO_AYUDA
    {
        public T_GENM_TIPO_SERVICIO_AYUDA() { }

        [DataMember]
        public string XID_TIPO_SERVICIO_AYUDA { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string  NOM_ARCHIVO { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
        [DataMember]
        public string LOGIN { get; set; }
        [DataMember]
        public string STR_FEC_ACT { get; set; }
    }
}
