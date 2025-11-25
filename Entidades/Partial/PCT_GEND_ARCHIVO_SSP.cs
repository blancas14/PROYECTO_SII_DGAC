using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ARCHIVO_SSP
    {
        public T_GEND_ARCHIVO_SSP()
        {
        }

        [DataMember]
        public string XID_ARCHIVO_SSP { get; set; }

        [DataMember]
        public int ID_TIPO_SUCESO { get; set; }

    }
}
