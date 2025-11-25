using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_CAPACITACION_FILE
    {
        [DataMember]
        public int ID_CAPACITACION_FILE { get; set; }

        [DataMember]
        public int ID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public string NOM_FILE { get; set; }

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


    }
}
