using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RESPUESTA_RAI
    {
        public T_GENM_RESPUESTA_RAI() { }

        [DataMember]
        public string XID_RESPUESTA_RAI { get; set; }

        [DataMember]
        public string XD_DATOS_RAI { get; set; }
                

    }
}
