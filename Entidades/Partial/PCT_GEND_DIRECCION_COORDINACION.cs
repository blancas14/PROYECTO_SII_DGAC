using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DIRECCION_COORDINACION
    {
        public T_GEND_DIRECCION_COORDINACION() { }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_DIRECCION_MTC { get; set; }

        [DataMember]
        public string DES_DIRECCION { get; set; }

        [DataMember]
        public string DES_COORDINACION { get; set; }

        [DataMember]
        public bool COUNT_ESPECIALIDAD { get; set; }

        [DataMember]
        public bool COUNT_PROGRAMA { get; set; }

        [DataMember]
        public List<T_GEND_COORD_TEC_ESPECIALIDAD> l_GEND_COORD_TEC_ESPECIALIDAD { get; set; }

        [DataMember]
        public List<T_GENM_TRABAJADOR> l_GENM_TRABAJADOR { get; set; }

        [DataMember]
        public List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD { get; set; }

        [DataMember]
        public List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION { get; set; }

    }
}
