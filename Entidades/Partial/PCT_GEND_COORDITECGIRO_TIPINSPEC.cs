using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_COORDITECGIRO_TIPINSPEC
    {
        public T_GEND_COORDITECGIRO_TIPINSPEC(){}

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

    }
}
