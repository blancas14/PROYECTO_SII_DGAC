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
    public partial class T_GEND_CONSE_AFECTADA
    {
        [DataMember]
        public int ID_CONSE_AFECTADA { get; set; }

        [DataMember]
        public int ID_AFECTACION { get; set; }

        [DataMember]
        public int ID_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
