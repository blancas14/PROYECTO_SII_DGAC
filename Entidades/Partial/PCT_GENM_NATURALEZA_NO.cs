using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_NATURALEZA_NO
    {
        public T_GENM_NATURALEZA_NO() { }

        [DataMember]
        public string XID_NATURALEZA_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_CODIGO_ATA { get; set; }

        [DataMember]
        public List<T_MAE_CODIGO_ATA> l_T_MAE_CODIGO_ATA { get; set; }
    }
}
