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
    public partial class T_GENM_BANCO_PREGUNTA_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_BANCO_PREGUNTA_PVE { get; set; }

        [DataMember]
        public int ID_TEMA_PVE { get; set; }

        [DataMember]
        public string COD_PREGUNTA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Descripción es obligatorio.")]
        [MaxLength(4000, ErrorMessage = "El campo Descripción debe ser un tipo de cadena o matriz con una longitud máxima de '4000'.")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Opción A es obligatorio.")]
        [MaxLength(500, ErrorMessage = "El campo Opción A debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string OPCION_A { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Opción B es obligatorio.")]
        [MaxLength(500, ErrorMessage = "El campo Opción B debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string OPCION_B { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Opción C es obligatorio.")]
        [MaxLength(500, ErrorMessage = "El campo Opción C debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string OPCION_C { get; set; }

        [DataMember]
        [MaxLength(500, ErrorMessage = "El campo Opción D debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string OPCION_D { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Respuesta es obligatorio.")]
        public string RPTA_CORRECTA { get; set; }

        [DataMember]
        public int PUNTAJE { get; set; }

        [DataMember]
        public string URL_FOTOGRAFIA { get; set; }

        [DataMember]
        public string NOMBRE_IMAGEN { get; set; }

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
