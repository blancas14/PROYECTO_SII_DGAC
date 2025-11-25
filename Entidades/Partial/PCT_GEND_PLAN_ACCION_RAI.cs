using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PLAN_ACCION_RAI
    {
        public T_GEND_PLAN_ACCION_RAI() { }

        [DataMember]
        public string XID_DET_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public string XID_PLAN_ACCION_RAI { get; set; }

        [DataMember]
        public int IDENTIFICADOR { get; set; }

        [DataMember]
        public string FECHA_INICIO_PLAN { get; set; }

        [DataMember]
        public string FECHA_TERMINO_PLAN { get; set; }
    }
}
