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
    public partial class T_GEND_MENSAJE_ERROR_RAI
    {
        [DataMember]
        public int ID_MENSAJE_ERROR_RAI { get; set; }

        [DataMember]
        public int ID_REPORTE_RAI { get; set; }

        [DataMember]
        public string CAMPO { get; set; }

        [DataMember]
        public string MENSAJE_ERROR { get; set; }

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
