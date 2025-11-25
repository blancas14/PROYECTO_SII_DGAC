using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_PV_AREA_EVALUACION
    {
        public T_MAE_PV_AREA_EVALUACION() { }

        [DataMember]
        public string XID_PV_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_PV_AUTOR_EVALUACION { get; set; }

    }
}
