using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{

    public partial class T_GENM_CONTACTO_AUTORIZACION
    {
        public T_GENM_CONTACTO_AUTORIZACION() { }

        [DataMember]
        public string XCONTACTO_AUTORIZACION { get; set; }

        [DataMember]
        public string XAUTORIZACION { get; set; }

        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XPERSONA_NATURAL { get; set; }

        [DataMember]
        //[Required(ErrorMessage = "Debe seleccionar el cargo")]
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


    }
}

