using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_INSPECTOR_DGAC
    {
        [DataMember]
        public string XID_INSPECTOR_DGAC { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Persona Natural es obligatorio.")]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Dirección MTC es obligatorio.")]
        public string XID_DIRECCION_MTC { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Coordinación Técnica es obligatorio.")]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string DESC_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string DESC_DIRECCION_MTC { get; set; }

        [DataMember]
        [MaxLength(100, ErrorMessage = "El campo Numero Resolución no debe contener más de 100 caracteres.")]
        public string NUMERO_RESOLUCION { get; set; }

        [DataMember]
        public string URL_FOTOGRAFIA { get; set; }

        [DataMember]
        public T_GEND_INSPECTOR_CARD Object_Inspector_Card { get; set; }
    }
}
