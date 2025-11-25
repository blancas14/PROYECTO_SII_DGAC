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
    public partial class T_GEND_INFRACTOR_JIAC 
    {
        [DataMember]
        public int ID_INFRACTOR_JIAC { get; set; }

        [DataMember]
        public int ID_INFRACCION { get; set; }

        [DataMember]
        public int ID_TIPO_INFRACTOR { get; set; }

        [DataMember]
        public int ID_CATEGORIA_INFRACTOR { get; set; }

        [DataMember]
        public int ID_INFRACTOR { get; set; }

        [DataMember]
        public string NOMBRE_INFRACTOR { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string NUM_DOCUMENTO { get; set; }

        [DataMember]
        public int ID_USUARIO_ASIGNACION { get; set; }

        [DataMember]
        public DateTime FEC_ASIGNACION { get; set; }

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
