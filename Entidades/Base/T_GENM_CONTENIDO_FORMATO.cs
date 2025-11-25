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
    public partial class T_GENM_CONTENIDO_FORMATO : BEPaginacion
    {
        [DataMember]
        public int ID_CONTENIDO_FORMATO { get; set; }

        [DataMember]
        public int ID_FORMATO_AMBIENTAL { get; set; }
        
        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public int POSICION { get; set; }

        [DataMember]
        public int ID_CONTENIDO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Es una cabecera?")]
        public bool FLG_CABECERA { get; set; }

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
