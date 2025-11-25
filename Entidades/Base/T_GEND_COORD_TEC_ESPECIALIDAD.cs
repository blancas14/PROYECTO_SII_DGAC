using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GEND_COORD_TEC_ESPECIALIDAD : BEPaginacion
    {
        [DataMember]
        public int ID_COORD_TEC_ESPECIALIDAD { get; set; }

        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }

        [DataMember]
        public int ID_ESPECIALIDAD { get; set; }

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
