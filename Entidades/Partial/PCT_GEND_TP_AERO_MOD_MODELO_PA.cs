using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_TP_AERO_MOD_MODELO_PA
    {
        public T_GEND_TP_AERO_MOD_MODELO_PA() { }

        [DataMember]
        public string XID_TP_AERO_MOD_MODELO_PA { get; set; }

        [DataMember]
        public string XID_TIPO_AERONAVE_MODELO { get; set; }

        [DataMember]
        public string XID_MODELO_AERON_PA_LIC { get; set; }

        [DataMember]
        public string DES_ABREVIACION { get; set; }

        [DataMember]
        public string DES_MODELO_AERONAVE { get; set; }

        [DataMember]
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> T_MAE_MODELO_TIPO_AERONAVE_PA { get; set; }

        [DataMember]
        public List<T_MAE_MODELO_AERON_PA_LIC> T_MAE_MODELO_AERONAVE_PA_LIC { get; set; }

        public List<string> XIDTIPOAERONAVEMODELO { get; set; }
    }
}
