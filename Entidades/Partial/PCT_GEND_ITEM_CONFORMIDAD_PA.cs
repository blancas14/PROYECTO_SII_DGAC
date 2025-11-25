using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ITEM_CONFORMIDAD_PA
    {
        public T_GEND_ITEM_CONFORMIDAD_PA()
        {

        }
        [DataMember]
        public string XDECLACONFORMIDADPA { get; set; }

        [DataMember]
        public string XITEM_CONFORMIDAD_PA { get; set; }

        [DataMember]
        public string XTIPO_LEYENDA_PA { get; set; }

        [DataMember]
        public string XDECLA_CONFORMIDAD_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }
    }
}
