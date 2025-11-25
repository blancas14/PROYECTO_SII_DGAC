using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_HABILITACION_EPT
    {
        [DataMember]
        public int ID_HABILITACION_EPT { get; set; }
        [DataMember]
        public int ID_RAP_CERTI_OFI { get; set; }
        [DataMember]
        [MaxLength(250)]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public int VIGENCIA { get; set; }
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
