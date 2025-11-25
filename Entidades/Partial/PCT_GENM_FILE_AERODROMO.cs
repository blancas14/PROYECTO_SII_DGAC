using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_FILE_AERODROMO
    {
        public T_GENM_FILE_AERODROMO() { }
        [DataMember]
        public string XID_FILE_AERODROMO { get; set; }
        [DataMember]
        public string XID_AERODROMO { get; set; }
        [DataMember]
        public string TIPO_FILE { get; set; }
        [DataMember]
        public string STR_USUARIO_REG { get; set; }
        [DataMember]
        public string XFEC_REG { get; set; }
    }
}
