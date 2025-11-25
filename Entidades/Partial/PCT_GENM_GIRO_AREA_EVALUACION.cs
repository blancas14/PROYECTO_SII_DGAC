using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_GIRO_AREA_EVALUACION : BEPaginacion
    {

        public T_GENM_GIRO_AREA_EVALUACION() { }

        [DataMember]
        public string XID_GIRO_AREA_EVALUACION { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string DESC_AREA_EVALUACION { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_GenmGiro { get; set; }

        [DataMember]
        public List<T_MAE_AREA_EVALUACION> l_Mae_AreaEvaluacion { get; set; }

        [DataMember]
        public string TAG_AREA_EVALUACION { get; set; }


    }
}
