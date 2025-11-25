using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ACCION_CONTROL_DGAC 
    {
        public T_GEND_ACCION_CONTROL_DGAC()
        { }

        [DataMember]
        public string XID_DACCION_CONTROL { get; set; }

        [DataMember]
        public string XID_ACCION_CONTROL { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }
    }
}
