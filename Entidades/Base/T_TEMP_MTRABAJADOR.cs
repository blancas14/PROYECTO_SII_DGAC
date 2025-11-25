using System;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_TEMP_MTRABAJADOR
    {
        [DataMember]
        public int ID_T_MTRABAJADOR { get; set; }

        [DataMember] 
        public int ID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        public int ID_MTRABAJADOR { get; set; }

        [DataMember] 
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string PASSWORD { get; set; }

        [DataMember]
        public int PRIVILEGIO { get; set; }

        [DataMember]
        public bool FLG_HABILITADO { get; set; }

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
