using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_PERFIL_URL
    {
        public T_GEND_PERFIL_URL()
        {
        }

        [DataMember]
        public string XID_PERFIL { get; set; }

        [DataMember]
        public string URL { get; set; }

        [DataMember]
        public string CONTROLADOR { get; set; }

        [DataMember]
        public string VISTA { get; set; }
    }
}
