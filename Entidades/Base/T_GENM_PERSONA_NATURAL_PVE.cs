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
    public partial class T_GENM_PERSONA_NATURAL_PVE : BEPaginacion
    {
        [DataMember]
        public int ID_PERSONA_NATURAL_PVE { get; set; }

        [DataMember]
        public int ID_USUARIO_PVE { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Numero Documento es obligatorio.")]
        [MaxLength(15, ErrorMessage = "El campo Numero Documento debe ser un tipo de cadena o matriz con una longitud máxima de '15'.")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Apellido Paterno es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Apellido Paterno debe ser un tipo de cadena o matriz con una longitud máxima de '200'.")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [MaxLength(200, ErrorMessage = "El campo Apellido Materno debe ser un tipo de cadena o matriz con una longitud máxima de '200'.")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Nombres es obligatorio.")]
        [MaxLength(200, ErrorMessage = "El campo Nombres debe ser un tipo de cadena o matriz con una longitud máxima de '200'.")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo E-Mail es obligatorio.")]
        [MaxLength(100, ErrorMessage = "El campo E-Mail debe ser un tipo de cadena o matriz con una longitud máxima de '100'.")]
        [EmailAddress(ErrorMessage = "El campo E-Mail no es una dirección de correo electrónico válida.")]
        public string CORREO { get; set; }

        [DataMember]
        [MaxLength(10, ErrorMessage = "El campo Fecha Nacimiento debe ser un tipo de cadena o matriz con una longitud máxima de '10'.")]
        [RegularExpression("(((0|1)[0-9]|2[0-9]|3[0-1])\\/(0[1-9]|1[0-2])\\/((19|20)\\d\\d))$", ErrorMessage = "El campo Fecha Nacimiento no es una fecha válida.")]
        public string FECHA_NACIMIENTO { get; set; }

        [DataMember]
        [MaxLength(500, ErrorMessage = "El campo Dirección debe ser un tipo de cadena o matriz con una longitud máxima de '500'.")]
        public string DIRECCION { get; set; }

        [DataMember]
        [MaxLength(15, ErrorMessage = "El campo Dirección debe ser un tipo de cadena o matriz con una longitud máxima de '15'.")]
        [Phone(ErrorMessage = "El campo Telefono no es un número de teléfono válido.")]
        public string TELEFONO { get; set; }

        [DataMember]
        public string URL_FOTOGRAFIA { get; set; }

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
