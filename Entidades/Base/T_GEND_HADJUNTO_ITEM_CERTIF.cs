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
    public partial class T_GEND_HADJUNTO_ITEM_CERTIF : BEPaginacion
    {
        [DataMember]
        public int ID_HADJUNTO_ITEM { get; set; }

        [DataMember]
        public int ID_HDESIGNACION_RESPUESTA { get; set; }

        [Display(Name = "Nombre del archivo")]
        [DataMember]
        [Required]
        [MaxLength(50, ErrorMessage = "El campo Nombre del archivo debe ser un texto con una longitud máxima de '100'.")]
        public string DESC_ADJUNTO { get; set; }

        [DataMember]
        public string NOM_FILE { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public string STR_FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
