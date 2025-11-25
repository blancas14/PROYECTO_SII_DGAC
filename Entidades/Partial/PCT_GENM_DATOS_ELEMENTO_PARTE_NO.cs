using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_ELEMENTO_PARTE_NO
    {
        public T_GENM_DATOS_ELEMENTO_PARTE_NO()
        {
        }
        [DataMember]
        public string XID_DATOS_ELEMENTO_PARTE_NO { get; set; }

        [DataMember]
        public string XID_DATOS_BASICO_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PARTE { get; set; }

        [DataMember]
        public string XID_MODELO_PARTE { get; set; }

        [DataMember]
        public string DESC_FABRICANTE_PARTE { get; set; }

        [DataMember]
        public string DESC_MODELO_PARTE { get; set; }
    }
}
