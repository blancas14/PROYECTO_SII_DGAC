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
    public partial class T_GENM_NOTIFICACION_RAI : BEPaginacion
    {
        [DataMember]
        public int ID_NOTIFICACION_RAI { get; set; }

        [DataMember]
        [Display(Name = "Fecha Notificación")]
        public DateTime? FECHA_NOTIFICACION { get; set; }

        [DataMember]
        public string ANIO_NOTIFICACION { get; set; }

        [DataMember]
        public string NUM_NOTIFICACION { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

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
