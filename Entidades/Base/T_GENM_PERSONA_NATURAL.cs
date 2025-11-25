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
    public partial class T_GENM_PERSONA_NATURAL  : BEPaginacion 
    {
        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int Id_Persona { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        //*****[Required(ErrorMessage = "Debe ingresar Nombre o Nombres")]
        public string NOMBRE { get; set; }

        [DataMember]
        [Display(Name = "Apellido Paterno")]
        //*****[Required(ErrorMessage = "Debe ingresar Apellido Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Apellido Materno")]
        //[Required(ErrorMessage = "Debe ingresar Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public Int32 ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public string TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "N° documento")]
        [RegularExpression("^[0-9a-zA-Z]+$", ErrorMessage = "Número de documento: Ingrese solo números. En caso de pasaportes extranjeros se permiten letras.")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "E-mail")]
        [RegularExpression("^[_a-z0-9-]+(.[_a-z0-9-]+)*@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$", ErrorMessage = "Mail incorrecto")]
        public string CORREO { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(15, ErrorMessage = "El Telefono no puede superar los 15 caracteres.")]
        public string TELEFONO { get; set; }

        [Display(Name = "Teléfono Adicional")]
        [StringLength(15, ErrorMessage = "El Telefono Adicional no puede superar los 15 caracteres.")]
        public string TELEFONO_ADICIONAL { get; set; }

        [Display(Name = "Dirección")]
        public string DIRECCION { get; set; }

        [Display(Name = "Estado Civil")]
        public int ID_TIPO_ESTADO_CIVIL { get; set; }

        [Display(Name = "Genero")]
        public int ID_TIPO_GENERO { get; set; }

        [Display(Name = "Pais")]
        public int ID_PAIS { get; set; }

        [Display(Name = "Nacionalidad")]
        public int ID_NACIONALIDAD { get; set; }

        [Display(Name = "Ubigeo")]
        public string UBIGEO { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }
        
        [Display(Name = "F. Nacimiento")]
        public string FECHA_NACIMIENTO { get; set; }
        
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public bool FLG_IMG_RENIEC { get; set; }

        [Display(Name = "Dirección")]
        public string DIRECCION_RENIEC { get; set; }
        [DataMember]
        public DateTime? FEC_CONSULTA_RENIEC { get; set; }
        [DataMember]
        public DateTime? FEC_PROX_CONSULTA_RENIEC { get; set; }

        /*UBIGEO DE RENIEC*/
        [DataMember]
        public string XDEPARTAMENTO_RENIEC { get; set; }
        [DataMember]
        public string XPROVINCIA_RENIEC { get; set; }
        [DataMember]
        public string XDISTRITO_RENIEC { get; set; }

        /*UBIGEO DE NACIMIENTO*/
        [DataMember]
        public string XDEPARTAMENTO_NAC { get; set; }
        [DataMember]
        public string XPROVINCIA_NAC { get; set; }
        [DataMember]
        public string XDISTRITO_NAC { get; set; }

        [DataMember]
        public string  GRUPO_SANGUINEO { get; set; }
        [DataMember]
        public string CELULAR { get; set; }
        [DataMember]
        public string RUC { get; set; }

        [DataMember]
        public byte[] FOTO_RENIEC { get; set; }

        [DataMember]
        public string STR_FOTO_RENIEC { get; set; }

        [DataMember]
        [Display(Name = "Telefono Celular")]
        public string NUM_CELULAR { get; set; }

        [DataMember]
        [Display(Name = "E-mail")]
        [RegularExpression("^[_a-z0-9-]+(.[_a-z0-9-]+)*@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$", ErrorMessage = "Mail incorrecto")]
        public string CORREO_AVSEC { get; set; }
    }
}
