using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_RESPONSABLE_COORDI_TEC : BEPaginacion
    {
        [DataMember]
        public int ID_RESPONSABLE_COORDI_TEC { get; set; }
        [DataMember]
        public int ID_DIRECCION_COORDINACION { get; set; }
        [DataMember]
        public int ID_HTRABAJADOR { get; set; }
        [DataMember]
        public int FLG_SITUACION { get; set; }
        [DataMember]
        public bool FLG_JEFATURA { get; set; }
        [DataMember]
        public bool FLG_ENCARGATURA { get; set; }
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
