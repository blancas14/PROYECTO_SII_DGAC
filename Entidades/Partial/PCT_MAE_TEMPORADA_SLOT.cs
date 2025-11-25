using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TEMPORADA_SLOT
    {
        public T_MAE_TEMPORADA_SLOT() { }

        [DataMember]
        public string XID_TEMPORADA_SLOT { get; set; }

        [DataMember]
        public string DESC_FECHA_INICIO { get; set; }

        [DataMember]
        public string DESC_FECHA_FIN { get; set; }

        [DataMember]
        public string ESTADO_REGISTRO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string FECHA_REGISTRO { get; set; }

        [DataMember]
        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }
    }
}
