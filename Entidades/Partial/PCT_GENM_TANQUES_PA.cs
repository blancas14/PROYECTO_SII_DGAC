using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TANQUES_PA
    {
        public T_GENM_TANQUES_PA() { }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XTANQUES_PA { get; set; }
        
        [DataMember]
        public string XUNIDAD_MEDIDA_COMBUSTIBLE { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_CAP_OXIGENO { get; set; }

        [DataMember]
        public string XUNIDAD_MEDIDA_CAP_PASA { get; set; }

    }
}
