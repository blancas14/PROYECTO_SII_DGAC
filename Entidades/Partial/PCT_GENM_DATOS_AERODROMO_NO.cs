using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_AERODROMO_NO
    {
        public T_GENM_DATOS_AERODROMO_NO() { }

        [DataMember]
        public string XID_DATOS_AERODROMO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string XID_DEPENDENCIA_ATS { get; set; }

        [DataMember]
        public bool FLG_AERODROMO { get; set; }

        [DataMember]
        public string DESC_AEROPUERTO { get; set; }

        [DataMember]
        public bool FLG_DETERMINADO { get; set; }
    }
}
