using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_CERTI_OFI_HAB_EPT
    {
        [DataMember]
        public int ID_CERTI_OFI_HAB_EPT { get; set; }
        [DataMember]
        public int ID_CERTIFICACION_OFICIALES { get; set; }
        [DataMember]
        public int ID_HABILITACION_EPT { get; set; }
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
