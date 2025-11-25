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
    public partial class T_GENM_DERIVACION_PERMISO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_DERIVACION_PERMISO_AUT { get; set; }

        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }

        [DataMember]
        public int ID_AUTOR_EVALUA_ORIGEN { get; set; }

        [DataMember]
        public int ID_AUTOR_EVALUA_DESTINO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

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
