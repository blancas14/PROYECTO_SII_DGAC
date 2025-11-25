using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CRITERIO_ESPEC_RBS
    {
        public T_GENM_CRITERIO_ESPEC_RBS() { }

        [DataMember]
        public string XID_CRITERIO_ESPEC_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }        

        [DataMember]
        public string CRITERIO { get; set; }

        [DataMember]
        public List<T_GENM_CRITERIO_ESPEC_RBS> l_T_GENM_CRITERIO_ESPEC_RBS { get; set; }

        [DataMember]
        public List<T_GENM_POBLACION_RBS> l_T_GENM_POBLACION_RBS { get; set; }

        [DataMember]
        public List<T_GENM_POBLACION_RBS> listaT_GENM_POBLACION_RBS { get; set; }

        [DataMember]
        public List<T_GENM_LISTA_VERIFICACION_DSA> l_T_GENM_LISTA_VERIFICACION_DSA { get; set; }
        
        [DataMember]
        public string XID_POBLA_CRITERIO_RBS { get; set; }

        [DataMember]
        public int ID_POBLACION_RBS { get; set; }

        [DataMember]
        public int VALOR_MUESTRA { get; set; }

    }
}
