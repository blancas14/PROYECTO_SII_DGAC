using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERSONA_NATURAL
    {
        public T_GENM_PERSONA_NATURAL()
        {
        }

        [DataMember]
        [Display(Name = "Nombre Completo")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public string XPERSONANATURAL { get; set; }

        [DataMember]
        [Display(Name = "Tipo de documento")]
        //*****[Required(ErrorMessage = "Debe seleccionar Tipo de Documento")]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public List<T_GENM_PROVINCIA> T_GENM_PROVINCIA { get; set; }

        [DataMember]
        public List<T_GENM_DISTRITO> T_GENM_DISTRITO { get; set; }

        [DataMember]
        public List<T_GENM_DIRECCION> ListaDireccion { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> l_T_MAE_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_GENERO> l_T_MAE_TIPO_GENERO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_ESTADO_CIVIL> l_T_MAE_TIPO_ESTADO_CIVIL { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Pais Origen:")]
        public string XPAIS { get; set; }

        [DataMember]
        [Display(Name = "Nacionalidad Actual:")]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string XDEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "Provincia")]
        public string XPROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "Distrito")]
        public string XDISTRITO { get; set; }

        [DataMember]
        [Display(Name = "Género")]
        //*****[Required(ErrorMessage = "Debe seleccionar el Genero")]
        public string XTIPOGENERO { get; set; }

        [DataMember]
        [Display(Name = "E. Civil")]
        //*****[Required(ErrorMessage = "Debe seleccionar el estado Civil")]
        public string XTIPOESTADOCIVIL { get; set; }

        [DataMember]
        [Display(Name = "E. Civil")]
        //*****[Required(ErrorMessage = "Debe seleccionar el estado Civil")]
        public string XID_CESTADOCIVIL { get; set; }

        [DataMember]
        public string XFECHA_NACIMIENTO { get; set; }

        [DataMember]
        public string XID_USUARIO { get; set; }

        [DataMember]
        public string FOTO { get; set; }

        [DataMember]
        public string ESTADO_CIVIL { get; set; }

        [DataMember]
        public string PAIS { get; set; }

        [DataMember]
        public string RESTRICCION { get; set; }

        [DataMember]
        public string DIRECCION2 { get; set; }

        [DataMember]
        public string CORREO_INSTITUCIONAL { get; set; }

        [DataMember]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_NIVEL_EDUCATIVO { get; set; }
        [DataMember]
        public string DESC_UBIGEO_RENIEC { get; set; }
        [DataMember]
        public string CODIGO_OACI { get; set; }
        #region DATOS FAMILIAR
        [DataMember]
        public string XID_PERSONA_PARENTESCO { get; set; }
        [DataMember]
        public string XID_CONOCIDO_PARENTESCO { get; set; }
        [DataMember]
        public string XID_TIPO_PARENTESCO { get; set; }
        [DataMember]
        public bool FLG_RESPONSABLE { get; set; }

        [DataMember]
        public T_GENM_USUARIO o_GENM_USUARIO { get; set; }
        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> L_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public T_GENM_PERSONA_JURIDICA o_T_GENM_PERSONA_JURIDICA { get; set; }

        #endregion

        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public bool FLG_EMPRESA { get; set; }

        //USADO EN APTOS MEDICOS Y FICHA DE EXAMEN
        [DataMember]
        public string XID_DESCRIPCION_FISICA { get; set; }
        [DataMember]
        public string XID_COLOR_CABELLO { get; set; }
        [DataMember]
        public string XID_COLOR_OJOS { get; set; }
        [DataMember]
        public string XID_PACIENTE { get; set; }
        [DataMember]
        public string XID_TIPO_SANGRE { get; set; }
        [DataMember]
        public string LUGAR_NACIMIENTO { get; set; }
        [DataMember]
        public string FLG_NACIDO_EXTRANJERO { get; set; }
        [DataMember]
        public bool FLG_APTO { get; set; }
        [DataMember]
        public string MOTIVO_APTO { get; set; }
        [DataMember]
        public bool FLG_DISPENSA_MEDICA { get; set; }
        [DataMember]
        public bool FLG_MISMO_LOCAL_MEDICO { get; set; }
        [DataMember]
        public bool FLG_TIENE_FICHA_MEDICA { get; set; }
        [DataMember]
        public T_GENM_FICHA_EXAMEN O_GENM_FICHA_EXAMEN { get; set; }
    }
}
