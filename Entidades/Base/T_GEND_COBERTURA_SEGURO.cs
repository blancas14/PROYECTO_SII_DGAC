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
    public partial class T_GEND_COBERTURA_SEGURO : BEPaginacion
    {
        
        [DataMember]
        public int ID_COBERTURA_SEGURO { get; set; }
        [DataMember]
        public int ID_SEGUROS { get; set; } 
        [DataMember]
        public int ID_TIPO_COBERTURA { get; set; }
        [DataMember]
        public double MONTO { get; set; } 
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
