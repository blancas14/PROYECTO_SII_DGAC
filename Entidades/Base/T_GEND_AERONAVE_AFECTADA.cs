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
    public partial class T_GEND_AERONAVE_AFECTADA
    {
        [DataMember]
        public int ID_AERONAVE_AFECTADA { get; set; }

        [DataMember]
        public int ID_AFECTACION { get; set; }

        [DataMember]
        public int ID_PARTE_AERONAVE { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
