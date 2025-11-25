using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_TR_FILE_EXPERIENCIA
    {
        [DataMember]
        public int ID_TRABAJADOR_FILE_EXP { get; set; }
        [DataMember]
        public int ID_TRABAJADOR_EXPERIENCIA { get; set; }
        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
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


        [DataMember]
        public string XID_TRABAJADOR_FILE_EXP { get; set; }
        [DataMember]
        public string XID_TRABAJADOR_EXPERIENCIA { get; set; }

    }
}
