using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_REPLICA_VIGILANCIA
    {
        public T_GENM_REPLICA_VIGILANCIA() { }

        [DataMember]
        public string XID_REPLICA_VIGILANCIA { get; set; }

        [DataMember]
        public string DESC_ANO { get; set; }


        [DataMember]
        public string DESC_CT { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_MAE_ANO { get; set; }


    }
}
