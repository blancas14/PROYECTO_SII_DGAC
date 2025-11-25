using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_MATRIZ_RBS
    {
        public T_GENM_MATRIZ_RBS() { }

        [DataMember]
        public string XID_MATRIZ_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }
        

        [DataMember]
        public List<T_GENM_MATRIZ_RBS> l_T_GENM_MATRIZ_RBS { get; set; }

        [DataMember]
        public List<T_GENM_INTENSIDAD_RBS> l_T_GENM_INTENSIDAD_RBS { get; set; }
         
        [DataMember]
        public T_GENM_RESULTADO_MATRIZ_RBS o_T_GENM_RESULTADO_MATRIZ_RBS { get; set; }
        

    }
}
