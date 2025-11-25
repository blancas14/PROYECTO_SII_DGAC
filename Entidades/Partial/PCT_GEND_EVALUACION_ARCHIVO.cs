using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EVALUACION_ARCHIVO
    {
        public T_GEND_EVALUACION_ARCHIVO()
        {
        }

        [DataMember]
        public string XID_EVALUACION_ARCHIVO { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMPLEMENTARIA { get; set; }
    }
}
