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
    public partial class T_MAE_SISTEMA_PROPULSION_PA
    {
        [DataMember]
        public int ID_SISTEMA_PROPULSION { get; set; }

        [DataMember]
        public string DESCRIPCION_GENERAL { get; set; }

        [DataMember]
        public string DESCRIPCION_ESPECIFICA { get; set; }

        [DataMember]
        public string ABREVIACION { get; set; }

        [DataMember]
        public bool FLG_STADO { get; set; }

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
