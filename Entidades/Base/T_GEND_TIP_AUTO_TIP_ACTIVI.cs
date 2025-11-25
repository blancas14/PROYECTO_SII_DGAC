using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_TIP_AUTO_TIP_ACTIV
    {

        [DataMember]
        public int ID_TIP_AUTO_TIP_ACTIVI { get; set; }
        [DataMember]
        public int ID_TIPO_AUTORIZACION { get; set; }
        [DataMember]
        public int ID_TIPO_ACTIVIDAD_AUTORIZAC { get; set; }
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
