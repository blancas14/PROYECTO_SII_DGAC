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
    public partial class T_MAE_CATEGORIA_ORP_RBS
    {
        [DataMember]
        public int ID_CATEGORIA_ORP_RBS { get; set; }

        [DataMember]
        public string RANGO { get; set; }

        [DataMember]
        public int PUNTAJE { get; set; }

        [DataMember]
        public string RANGO_I { get; set; }

        [DataMember]
        public string RANGO_F { get; set; }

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
