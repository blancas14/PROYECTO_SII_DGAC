using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_INDICADOR_ANIO_RBS
    {
        public T_GEND_INDICADOR_ANIO_RBS()
        {
        }

        [DataMember]
        public string XID_INDICADOR_ANIO_RBS { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string PROMEDIO { get; set; }

        [DataMember]
        public string DESVIACION { get; set; }

        [DataMember]
        public string XID_INDICADOR_RBS { get; set; }

        [DataMember]
        public string TARGET_LINE { get; set; }


        [DataMember]
        public List<T_MAE_INDICADOR_RBS> l_T_MAE_INDICADOR_RBS { get; set; }

        [DataMember]
        public List<T_GEND_INDICADOR_ANIO_RBS> l_T_GEND_INDICADOR_ANIO_RBS { get; set; }

        [DataMember]
        public List<T_GEND_INDICADOR_ANIO_RBS> l_T_GEND_INDICADOR_ANIO_RBS_PRE { get; set; }

        [DataMember]
        public T_GENM_RESULT_INDICADOR_RBS o_T_GENM_RESULT_INDICADOR_RBS { get; set; }

        [DataMember]
        public T_GENM_RESULT_INDICADOR_RBS o_T_GENM_RESULT_INDICADOR_RBS_ANT { get; set; }

        [DataMember]
        public string AVE_1SD { get; set; }

        [DataMember]
        public string AVE_2SD { get; set; }

        [DataMember]
        public string AVE_3SD { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS_PRE { get; set; }


    }
}
