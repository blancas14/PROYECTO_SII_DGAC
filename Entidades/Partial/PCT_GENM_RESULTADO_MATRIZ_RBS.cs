using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESULTADO_MATRIZ_RBS
    {
        public T_GENM_RESULTADO_MATRIZ_RBS() { }

        [DataMember]
        public string XID_RESULTADO_MATRIZ_RBS { get; set; }

        [DataMember]
        public string COLUMNA_INTENSIDAD { get; set; }

        [DataMember]
        public string COLOR { get; set; }

    }
}
