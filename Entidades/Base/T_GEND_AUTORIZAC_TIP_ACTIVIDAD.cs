using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_AUTORIZAC_TIP_ACTIVIDAD
    {
        [DataMember]
        public int ID_AUTORIZAC_TIP_ACTIVIDAD { get; set; }
        [DataMember]
        public int ID__AUTORIZACION { get; set; }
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
