using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CONTACTO_PNATURAL
    {

        public T_GENM_CONTACTO_PNATURAL()
        {
        }

        //ID DEL CONTACTO PERSONA NATURAL
        [DataMember]
        public string XID_CPNATURAL { get; set; }

        //ID TIPO DE DOCUMENTO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Documento")]
        public string XID_CTDOCUMENTO { get; set; }

        //ID PAIS DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "País Origen:")]
        public string XID_CPAIS { get; set; }

        //ID NACIONALIDAD DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Nacionalidad Actual:")]
        public string XID_CNACIONALIDAD { get; set; }

        //ID DEPARTAMENTO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Departamento")]
        public string XID_CDEPARTAMENTO { get; set; }

        //ID PROVINCIA DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Provincia")]
        public string XID_CPROVINCIA { get; set; }

        //ID DISTRITO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Distrito")]
        public string XID_CDISTRITO { get; set; }

        //ID GENERO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Genero")]
        public string XID_CGENERO { get; set; }

        //ID DEPARTAMENTO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "E. Civil")]
        public string XID_CESTADOCIVIL { get; set; }

        //ID CARGO DEL CONTACTO PERSONA NATURAL
        [DataMember]
        [Display(Name = "Cargo")]
        public string XCARGO { get; set; }

        //ID PERSONA NATURAL
        [DataMember]
        [Display(Name = "Persona Natural")]
        public string XID_PERSONA_NATURAL { get; set; }

        //ID TRABAJADOR
        [DataMember]
        [Display(Name = "Trabajador")]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XCONTACTO { get; set; }
        
        [DataMember]
        public bool FLG_PERSONAL_AERONAUTICO { get; set; }

    }
}
