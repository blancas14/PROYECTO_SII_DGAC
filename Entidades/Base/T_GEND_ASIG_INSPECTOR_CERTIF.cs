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
    public partial class T_GEND_ASIG_INSPECTOR_CERTIF : BEPaginacion
    {
        [DataMember]
        public int ID_ASIG_INSPECTOR_CERTIF { get; set; }

        [DataMember]
        public int ID_CERTIFICACION { get; set; }

        [DataMember]
        public int ID_PROCESO_CERTIFICACION { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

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

        [DataMember]
        public bool FLG_JPC { get; set; }
    }
}
