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
    public partial class T_MAE_CATEGORIA_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_CATEGORIA_PVE { get; set; }

        [DataMember]
        public string COD_CATEGORIA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(300, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '300'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int NOTA_APROBATORIA { get; set; }

        [DataMember]
        [MaxLength(500, ErrorMessage = "El campo Anotación debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string ANOTACION { get; set; }

        [DataMember]
        public int NRO_PREGUNTA_CATEGORIA { get; set; }

        [DataMember]
        public int TIEMPO_TOTAL { get; set; }

        [DataMember]
        public bool FLG_PUBLICADO { get; set; }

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
