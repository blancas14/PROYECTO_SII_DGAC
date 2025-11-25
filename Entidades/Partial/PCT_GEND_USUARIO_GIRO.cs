using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_USUARIO_GIRO
    {
        public T_GEND_USUARIO_GIRO()
        {
        }

        [DataMember]
        public string XID_USUARIO_GIRO { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XUSUARIO { get; set; }

    }
}
