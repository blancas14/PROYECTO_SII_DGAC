using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GENM_CONTACTO_CERTIFICACION
    {
        public T_GENM_CONTACTO_CERTIFICACION() { }

        [DataMember]
        public string XCONTACTO_CERTIFICACION { get; set; }

        [DataMember]
        public string XCERTIFICACION { get; set; }

        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XPERSONA_NATURAL { get; set; }

        [DataMember]
        public string XID_CONTACTO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "Debe seleccionar el cargo")]
        [Display(Name = "Cargo")]
        public string XCARGO { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "NOMBRES")]
        public string NOMBRES_DESC { get; set; }

        [DataMember]
        public string APELLIDOS { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [Display(Name = "Tipo Documento")]
        public string TIPO_DOCUMENTO { get; set; }

        [Display(Name = "Nro. Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [Display(Name = "Nombre Representante")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [Display(Name = "CARGO")]
        public string CARGO_DESCRIPCION { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }

        [DataMember]
        [Display(Name = "TELEFONO ADICIONAL")]
        public string TELEFONO_ADICIONAL { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public T_GENM_CARGO CargoContacto { get; set; }
        [DataMember]
        public T_GENM_PERSONA_NATURAL PersonaNatural { get; set; }
        [DataMember]
        public T_GENM_PERSONA_JURIDICA PersonaJuridica { get; set; }

        [DataMember]
        public string XPERSONAJURIDICA { get; set; }

        [DataMember]
        public string NOMBRE_CONTACTO { get; set; }

        [DataMember]
        public string CARGO { get; set; }
    }
}

