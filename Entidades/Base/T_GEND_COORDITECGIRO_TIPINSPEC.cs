using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_COORDITECGIRO_TIPINSPEC
    {
        [DataMember]
        public int ID_COORDITECGIRO_TIPINSPEC { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public int ID_COORDINACIONTEC_GIRO { get; set; }       

    }
}
