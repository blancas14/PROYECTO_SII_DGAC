using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_DIMENSION_SUBDIMENSION
    {
        public T_GEND_DIMENSION_SUBDIMENSION(){}

        [DataMember]
        public string XID_DET_DIMENSION { get; set; }

        [DataMember]
        public string DESCRIPCION_LISTA { get; set; }

        [DataMember]
        public string DESCRIPCION_DIMENSION { get; set; }

        [DataMember]
        public string DESCRIPCION_SUBDIMENSION { get; set; }

        
    }
}
