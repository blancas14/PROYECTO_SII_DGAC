using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_EVALUADOR_EXAM_TEORICO
    {
        [DataMember]
        public string USERNAME { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }
    }
}
