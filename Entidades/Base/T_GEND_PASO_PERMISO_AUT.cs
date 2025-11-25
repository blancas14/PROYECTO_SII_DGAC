using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable()]
    public class T_GEND_PASO_PERMISO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_DPASO_PERMISO_AUT { get; set; }
        [DataMember]
        public int ID_PASO_PERMISO_AUT { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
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
