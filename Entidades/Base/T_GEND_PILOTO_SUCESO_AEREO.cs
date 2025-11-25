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
    public partial class T_GEND_PILOTO_SUCESO_AEREO : BEPaginacion
    {
        [DataMember]
        public int ID_PILOTO_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public string HABILITACIONES { get; set; }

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
