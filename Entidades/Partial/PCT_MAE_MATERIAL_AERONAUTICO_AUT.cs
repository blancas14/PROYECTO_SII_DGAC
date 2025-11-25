using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_MATERIAL_AERONAUTICO_AUT
    {
        public T_MAE_MATERIAL_AERONAUTICO_AUT() { }

        [DataMember]
        public string XID_MATERIAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_FABRICANTE_PA { get; set; }

        [DataMember]
        public string XID_MODELO_PA { get; set; }

        [DataMember]
        public string DESC_FABRICANTE { get; set; }

        [DataMember]
        public string DESC_MODELO { get; set; }

        [DataMember]
        public string XID_TIPO_MODELO_AERONAVE_PA { get; set; }

        [DataMember]
        public int ID_AERONAVE_PA { get; set; }

        [DataMember]
        public string XID_AERONAVE_PA { get; set; }
    }
}
