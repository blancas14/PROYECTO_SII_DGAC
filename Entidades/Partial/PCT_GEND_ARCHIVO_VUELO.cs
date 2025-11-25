using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_VUELO
    {
        public T_GEND_ARCHIVO_VUELO()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_VUELO { get; set; }

        [DataMember]
        public string XID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        public string XID_TIPO_ARCHIVO { get; set; }
    }
}
