using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_MAE_ESTADO_SOLICITUD_RPAS
    {
        [DataMember]
        public int ID_ESTADO_SOLICITUD_RPAS { get; set; }
        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public string COLOR { get; set; }
        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
