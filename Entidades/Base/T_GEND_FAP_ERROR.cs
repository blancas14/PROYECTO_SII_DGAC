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
    public partial class T_GEND_FAP_ERROR
    {
        [DataMember]
        public int ID_FAP_ERROR { get; set; }

        [DataMember]
        public int ID_FAP { get; set; }

        [DataMember]
        public string DESCRIPCION_ERROR { get; set; }

        [DataMember]
        public string NUM_HISTORIA_CLINICA { get; set; }

        [DataMember]
        public int NUM_REGISTRO { get; set; }
        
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
