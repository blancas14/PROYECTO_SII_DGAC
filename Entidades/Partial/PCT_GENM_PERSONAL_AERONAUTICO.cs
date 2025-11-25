using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Entidades
{
    public class DateAsStringAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            try
            {
                Convert.ToDateTime(value);
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }
    }

    public partial class  T_GENM_PERSONAL_AERONAUTICO
    {
        public T_GENM_PERSONAL_AERONAUTICO()
        { }

        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        #region DATOS PRINCIPALES
        [DataMember]
        public string XID_PERSONA_NATURAL { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        [Required]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nº Documento")]
        [Required]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nº Documento")]
        public string NRO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Paterno")]
        [Required]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        [Required]
        public string NOMBRES { get; set; }

        [DataMember]
        [EmailAddress]
        [Display(Name = "E-mail")]
        public string CORREO { get; set; }

        [DataMember]
        [Display(Name = "Sexo")]
        [Required]
        public int ID_TIPO_GENERO { get; set; }

        [DataMember]
        [Display(Name = "Teléfono")]
        [Phone]
        public string TELEFONO { get; set; }

        [DataMember]
        [Display(Name = "Dirección")]
        [Required]
        public string DIRECCION { get; set; }

        [DataMember]
        public string DIRECCION2 { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Nacimiento")]
        public DateTime FECHA_NACIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Estado Civil")]
        [Required]
        public int ID_TIPO_ESTADO_CIVIL { get; set; }

        [DataMember]
        [Display(Name = "País")]
        [Required]
        public int ID_PAIS { get; set; }

        [DataMember]
        public string DESC_PAIS { get; set; }

        [DataMember]
        [Display(Name = "Nacionalidad")]
        [Required]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public string DESC_NACIONALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public int ID_DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "Provincia")]
        public int ID_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public int ID_DISTRITO { get; set; }
        #endregion

        #region BUSQUEDA
        [DataMember]
        [Display(Name = "Empresa")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Tipo Función")]
        public int ID_TIPO_FUNCION { get; set; }

        [DataMember]
        [Display(Name = "Ubigeo")]
        public string UBIGEO { get; set; }
        #endregion

        #region DROPDOWNLIST
        public List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO { get; set; }

        public List<T_MAE_TIPO_GENERO> l_MAE_TIPO_GENERO { get; set; }

        public List<T_MAE_TIPO_ESTADO_CIVIL> l_MAE_TIPO_ESTADO_CIVIL { get; set; }

        public List<T_GENM_PAIS> l_GENM_PAIS { get; set; }

        public List<T_MAE_NACIONALIDAD> l_MAE_NACIONALIDAD { get; set; }

        public List<T_GENM_DEPARTAMENTO> l_GENM_DEPARTAMENTO { get; set; }

        public List<T_GENM_PROVINCIA> l_GENM_PROVINCIA { get; set; }

        public List<T_GENM_DISTRITO> l_GENM_DISTRITO { get; set; }

        public List<T_MAE_COLOR_CABELLO> l_MAE_COLOR_CABELLO { get; set; }

        public List<T_MAE_COLOR_OJO> l_MAE_COLOR_OJO { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA { get; set; }

        public List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION { get; set; }

        public List<T_GENM_PERSONAL_AERONAUTICO> l_GEND_PERS_AERONAUT_NACIONALI { get; set; }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_VINCULO_LABORAL{ get; set; }

        public List<T_GENM_LICENCIA> l_GENM_LICENCIA { get; set; }

        public List<T_GENM_EVALUACION_LIC> l_GENM_EVALUACION_LIC { get; set; }

        public List<T_GENM_HABILITACION_LIC> l_GENM_HABILITACION_LIC { get; set; }

        public List<T_GENM_EVALUACION_HABILITACION> l_GENM_EVALUACION_HAB { get; set; }
        #endregion

        #region DESC
        public string DESC_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        [Display(Name = "Apellidos")]
        public string APELLIDOS { get; set; }

        [DataMember]
        [Display(Name = "Fecha de Nacimiento")]
        [Required]
        [DateAsString]
        public string XFECHA_NACIMIENTO { get; set; }

        [DataMember]
        public string DESC_TIPO_GENERO { get; set; }

        [DataMember]
        public string XDEPARTAMENTO { get; set; }

        [DataMember]
        public string XPROVINCIA { get; set; }

        [DataMember]
        public string XDISTRITO { get; set; }

        [DataMember]
        public string XNUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string XRAZON_SOCIAL { get; set; }

        public string DESC_TIPO_FUNCION { get; set; }

        public string XFECHA_INICIO { get; set; }

        public string XFECHA_TERMINO { get; set; }

        #endregion

        #region DOCUMENTOS

        [DataMember]
        public string ARCHIVO_FOTO { get; set; }

        [DataMember]
        public string RUTA_FOTO { get; set; }

        [DataMember]
        public string ARCHIVO_FIRMA { get; set; }

        [DataMember]
        public string RUTA_FIRMA { get; set; }

        [DataMember]
        public string FIRMA { get; set; }

        [DataMember]
        public string FOTO { get; set; }

        #endregion


        public List<T_GENM_PERSONAL_AERONAUTICO> l_PERSONAL_AERONAUTICO { get; set; }

        public int ID_OLD_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public bool FLAG_RESULT { get; set; }

        [DataMember]
        public string MESSAGE { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        public string XFECHA_APTO_MEDICO { get; set; }

        [DataMember]
        public T_GENM_LICENCIA o_Genm_Licencia { get; set; }

        [DataMember]
        public bool FLAG_ACCESO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION_LIC> l_Genm_habilitacion { get; set; }
        [DataMember]
        public List<T_GENM_EVALUACION_LIC> l_EvaluacionApto { get; set; }

        [DataMember]
        public List<T_GENM_EVALUACION_LIC> l_EvaluacionOACI { get; set; }

        #region EXTRANET20240529
        [DataMember]
        public bool FLG_VIGENTE { get; set; }
        #endregion

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XFECHA_EXPEDICION { get; set; }

        [DataMember]
        public string NRO_LICENCIA { get; set; }

        [DataMember]
        public string PASSWORD { get; set; }
    }
}
