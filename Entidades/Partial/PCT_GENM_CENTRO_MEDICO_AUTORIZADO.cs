using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CENTRO_MEDICO_AUTORIZADO
    {
        public T_GENM_CENTRO_MEDICO_AUTORIZADO() { }

        [DataMember]
        public string XID_CENTRO_MEDICO_AUTORIZADO { get; set; }
    }
}
