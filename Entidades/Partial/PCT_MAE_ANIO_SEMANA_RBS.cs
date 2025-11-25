using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ANIO_SEMANA_RBS
    {
        public T_MAE_ANIO_SEMANA_RBS() { }

        [DataMember]
        public string XID_ANIO_SEMANA_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }        

        [DataMember] 
        public List<T_MAE_ANIO_SEMANA_RBS> l_T_MAE_ANIO_SEMANA_RBS { get; set; }

        [DataMember]
        public List<T_GENM_LISTA_VERIFICACION_DSA> l_T_GENM_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public List<T_GEND_SEMANA_INSPEC_RBS> l_T_GEND_SEMANA_INSPEC_RBS { get; set; }

    }
}
