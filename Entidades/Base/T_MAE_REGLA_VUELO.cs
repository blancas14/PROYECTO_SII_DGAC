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
    public partial class T_MAE_REGLA_VUELO
    {
        [DataMember]
        public int ID_REGLA_VUELO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
