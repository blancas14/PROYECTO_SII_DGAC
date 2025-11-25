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
    public partial class T_GENM_CONTACTO_PNATURAL: BEPaginacion
    {
        [DataMember]
        public int ID_PERSONA_NATURAL_C { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRES_C { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        public string APELLIDO_PATERNO_C { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        public string APELLIDO_MATERNO_C { get; set; }

        [DataMember]
        [Display(Name = "N° Documento")]
        [RegularExpression("^[0-9]+$", ErrorMessage = "Número de documento: Ingrese solo números")]
        public string NUMERO_DOCUMENTO_C { get; set; }

        [DataMember]
        [Display(Name = "E-mail")]
        [RegularExpression("^[_a-z0-9-]+(.[_a-z0-9-]+)*@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$", ErrorMessage = "Mail incorrecto")]
        public string CORREO_C { get; set; }

        [DataMember]
        [Display(Name = "Documento")]
        public string ID_TIPO_DOCUMENTO_C { get; set; }

        [DataMember]
        [Display(Name = "Género")]
        public string ID_TIPO_GENERO_C { get; set; }

        [DataMember]
        [Display(Name = "E. Civil")]
        public string ID_TIPO_ESTADO_CIVIL_C { get; set; }

        [DataMember]
        [Display(Name = "Teléfono 1")]
        public string TELEFONO_C { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        public string DIRECCION_C { get; set; }

        [DataMember]
        [Display(Name = "Teléfono 2")]
        public string TELEFONO_ADICIONAL_C { get; set; }

        [DataMember]
        [Display(Name = "País")]
        public string ID_PAIS_C { get; set; }

        [DataMember]
        [Display(Name = "Nacionalidad")]
        public string ID_NACIONALIDAD_C { get; set; }

        [DataMember]
        [Display(Name = "F. Nacimiento")]
        public string FECHA_NACIMIENTO_C { get; set; }

        [DataMember]
        [Display(Name = "Ubigeo")]
        public string UBIGEO_C { get; set; }

        [DataMember]
        [Display(Name = "Dirección 2")]
        public string DIRECCION2_C { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO_C { get; set; }

        [DataMember]
        public int ID_USUARIO_REG_C { get; set; }
        [DataMember]
        public DateTime FEC_REG_C { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT_C { get; set; }
        [DataMember]
        public DateTime FEC_ACT_C { get; set; }

    }
}
