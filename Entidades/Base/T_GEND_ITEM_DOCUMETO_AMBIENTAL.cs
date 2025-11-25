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
    public partial class T_GEND_ITEM_DOCUMETO_AMBIENTAL : BEPaginacion
    {
        [DataMember]
        public int ID_ITEM_DOCUMETO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_DOCUMENTO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_CONTENIDO_FORMATO { get; set; }

        [DataMember]
        public int ID_TIPO_IMPACTO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_GRADO_AMBIENTAL { get; set; }

        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; }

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
