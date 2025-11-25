using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INTENSIDAD_RBS
    {
        public T_GENM_INTENSIDAD_RBS() { }

        [DataMember]
        public int XID_INTENSIDAD_RBS { get; set; }

        [DataMember]
        public string COLUMNA_INTENSIDAD { get; set; }
    }
}
