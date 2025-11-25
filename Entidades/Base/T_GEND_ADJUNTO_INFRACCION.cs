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
    public partial class T_GEND_ADJUNTO_INFRACCION : BEPaginacion
    {
        [DataMember]
        public int ID_ADJUNTO { get; set; }

        [DataMember]
        public int ID_DETALLE_INFRACCION { get; set; }

        [DataMember]
        [Required]
        [MaxLength(50, ErrorMessage = "El campo Nombre del archivo debe ser un texto con una longitud máxima de '100'.")]
        [Display(Name = "Nombre del archivo")]
        public string NOM_ARCHIVO { get; set; }

        [DataMember]
        public string NOM_FILE { get; set; }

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
