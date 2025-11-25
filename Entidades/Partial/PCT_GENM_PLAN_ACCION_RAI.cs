using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_ACCION_RAI
    {
        public T_GENM_PLAN_ACCION_RAI() { }

        [DataMember]
        public string XID_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public string XID_NOTIFICACION_RAI { get; set; }


        [DataMember]
        public string CADENA_FIRMA { get; set; }

        [DataMember]
        public string FECHA_PLAN { get; set; }

        [DataMember]
        public string NUM_ANO_PLAN { get; set; }

        [DataMember]
        public int ID_FILE_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public List<T_GEND_PLAN_ACCION_RAI> l_T_GEND_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public List<T_GEND_ARCHIVO_PLAN_ACCION_RAI> l_T_GEND_ARCHIVO_PLAN_ACCION_RAI { get; set; }
                

    }
}
