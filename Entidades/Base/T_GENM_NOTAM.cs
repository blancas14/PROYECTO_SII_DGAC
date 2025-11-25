using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_NOTAM : BEPaginacion
    {
        [DataMember]
        public int ID_NOTAM { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        public string HORA_INICIO { get; set; }

        [DataMember]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        public string HORA_FIN { get; set; }

        [DataMember]
        public string COMENTARIO { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
