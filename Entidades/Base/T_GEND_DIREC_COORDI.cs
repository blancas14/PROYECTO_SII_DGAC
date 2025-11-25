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
    public class T_GEND_DIREC_COORDI
    {
        [DataMember]
        public int ID_DIREC_COORDI { get; set; }

        [DataMember]
        public int ID_DIRECCION_MTC_RRHH { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA_RRHH { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        public bool FLG_CT { get; set; }

        [DataMember]
        public bool FLG_DIRECTOR { get; set; }
    }
}
