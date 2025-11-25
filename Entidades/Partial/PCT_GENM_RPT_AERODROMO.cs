using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RPT_AERODROMO
    {
        public T_GENM_RPT_AERODROMO()
        {
        }

        [DataMember]
        public string XID_RPT_AERODROMO { get; set; }

        [DataMember]
        public StringBuilder VIEW_REPORTE { get; set; }

        [DataMember]
        public string XID_DEPARTAMENTO { get; set; }
    }
}
