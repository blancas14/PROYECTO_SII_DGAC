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
    public partial class T_GEND_DET_DISCUS_SLOT
    {
        [DataMember]
        public int ID_DET_DISCUS_SLOT { get; set; }

        [DataMember]
        public int ID_DISCUSION_SLOT { get; set; }

        [DataMember]
        public int ID_SITUACION_SLOT { get; set; }

        [DataMember]
        public int PASO { get; set; }

        [DataMember]
        public string COMENTARIO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string FLG_USUARIO { get; set; }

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
