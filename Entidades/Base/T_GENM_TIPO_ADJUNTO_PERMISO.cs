using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_TIPO_ADJUNTO_PERMISO : BEPaginacion
    {
        [DataMember]
        public int ID_TIPO_ADJUNTO_PERMISO { get; set; }
        [DataMember]
        public int ID_PERMISO_AMBITO { get; set; }
        [DataMember]
        public int ID_TIPO_PERMISO_AUT { get; set; }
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
