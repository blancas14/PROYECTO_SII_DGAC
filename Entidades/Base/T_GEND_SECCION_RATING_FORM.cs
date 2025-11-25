using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_SECCION_RATING_FORM
    {
        [DataMember]
        public int ID_SECCION_RATING_FORM { get; set; }

        [DataMember]
        public int ID_RATING_FORM_PVE { get; set; }

        [DataMember]
        public int ID_ESTRUCTURA_SECCION_PVE { get; set; }

        [DataMember]
        public bool FLG_COMENTARIO { get; set; }

        [DataMember]
        public bool FLG_PARTIAL_SCORE { get; set; }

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
