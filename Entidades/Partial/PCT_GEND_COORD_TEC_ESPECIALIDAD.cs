using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_COORD_TEC_ESPECIALIDAD
    {
        public T_GEND_COORD_TEC_ESPECIALIDAD() { }

        [DataMember]
        public string XID_COORD_TEC_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public string DESC_COORDINACION { get; set; }

        [DataMember]
        public string DESC_DIRECCION { get; set; }

        [DataMember]
        public List<string> XID_ESPECIALIDAD { get; set; }

        [DataMember]
        public List<T_MAE_ESPECIALIDAD> l_MAE_ESPECIALIDAD { get; set; }

        [DataMember]
        public string STR_ESPECIALIDAD { get; set; }

        [DataMember]
        public string XESPECIALIDAD { get; set; }

        [DataMember]
        public bool FLG_CHECK { get; set; }
    }
}
