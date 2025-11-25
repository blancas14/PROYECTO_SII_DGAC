using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_VEHICULO_NO
    {
        public T_GENM_DATOS_VEHICULO_NO() { }

        [DataMember]
        public string XID_DATOS_VEHICULO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
    }
}
