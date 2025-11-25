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
    public partial class T_GEND_COORDINACIONTEC_GIRO
    {
        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

    }
}
