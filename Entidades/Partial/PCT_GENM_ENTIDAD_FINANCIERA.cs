using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ENTIDAD_FINANCIERA
    {
        public T_GENM_ENTIDAD_FINANCIERA()
        {   }

        [DataMember]
        public string   XID_HPERSONA_JURIDICA { get; set; }
    }
}
