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
    public partial class T_GENM_NOTIFICACION_SIIDGAC
    {
        [DataMember]
        public int ID_NOTIFICACION_SII_DGAC { get; set; }

        [DataMember]
        public int ID_DEPENDENCIA { get; set; }

        [DataMember]
        public int ID_TIPO_NOTIFICACION { get; set; }

        [DataMember]
        public int ID_SITUACION_NOTIFICACION { get; set; }

        [DataMember]
        public int ID_USUARIO_NOTIFICACION { get; set; }

        [DataMember]
        public DateTime FEC_NOTIFICACION { get; set; }

        [DataMember]
        public bool FLG_RECEPCION { get; set; }

        [DataMember]
        public DateTime FEC_RECEPCION { get; set; }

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
