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
    public partial class T_GEND_OFICIO_PS_EXTRANET
    {
        [DataMember]
        public int ID_OFICIO_PS_EXTRANET { get; set; }

        [DataMember]
        public int ID_OFICIO_INSPECCION_PS { get; set; }

        [DataMember]
        public int ID_DET_ARCHIVO_EXTRANET { get; set; }

        [DataMember]
        public int ID_TIPO_ARCHIVO_ORIGEN { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}
