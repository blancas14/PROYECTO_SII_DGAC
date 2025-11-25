using System;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_LOG_ASISTENCIA : BEPaginacion
    {
        [DataMember]
        public int ID_LOG_ASISTENCIA { get; set; }

        [DataMember] 
        public int ID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        public int ID_MTRABAJADOR { get; set; }

        [DataMember] 
        public DateTime FECHA_TIEMPO { get; set; }

        [DataMember]
        public int IN_OUT { get; set; }

        [DataMember]
        public int COD_VERIFICACION { get; set; }

        [DataMember]
        public string URL_CSV { get; set; }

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
