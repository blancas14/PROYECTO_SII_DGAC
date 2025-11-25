using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GENM_FICHA_EXAMEN
    {
        public T_GENM_FICHA_EXAMEN(){}
        [DataMember]
        public string XID_FICHA_EXAMEN { get; set; }
        [DataMember]
        public string XID_PERS_JUR_CENTRO_MED { get; set; }
        [DataMember]
        public string XID_LOCAL_MEDICO { get; set; }
        [DataMember]
        public string XID_PACIENTE { get; set; }
        [DataMember]
        [Display(Name = "1. Tipo Documento")]
        [Required(ErrorMessage = "El campo tipo documento es obligatorio.")]
        public string XID_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        [Display(Name = "6. Nacionalidad")]
        [Required(ErrorMessage = "El campo nacionalidad es obligatorio.")]
        public string XID_NACIONALIDAD { get; set; }
        [DataMember]
        [Display(Name = "9. Sexo")]
        [Required(ErrorMessage = "El campo sexo es obligatorio.")]
        public string XID_TIPO_GENERO { get; set; }
        [DataMember]
        [Display(Name = "10. Estado Civil")]
        [Required(ErrorMessage = "El campo estado civil es obligatorio.")]
        public string XID_TIPO_ESTADO_CIVIL { get; set; }
        [DataMember]
        [Display(Name = "11. Descripción Física")]
        [Required(ErrorMessage = "El campo descripción física es obligatorio.")]
        public string XID_TIPO_FISICO { get; set; }
        [DataMember]
        [Display(Name = "12. Color de Cabello")]
        [Required(ErrorMessage = "El campo color de cabello es obligatorio.")]
        public string XID_COLOR_CABELLO { get; set; }
        [DataMember]
        [Display(Name = "13. Color de Ojos")]
        [Required(ErrorMessage = "El campo color de ojos es obligatorio.")]
        public string XID_COLOR_OJO { get; set; }
        [DataMember]
        [Display(Name = "14. Departamento")]
        [Required(ErrorMessage = "El campo departamento es obligatorio.")]
        public string XID_DEPARTAMENTO { get; set; }
        [DataMember]
        [Display(Name = "15. Provincia")]
        [Required(ErrorMessage = "El campo provincia es obligatorio.")]
        public string XID_PROVINCIA { get; set; }
        [DataMember]
        [Display(Name = "16. Distrito")]
        [Required(ErrorMessage = "El campo distrito es obligatorio.")]
        public string XID_DISTRITO { get; set; }
        [DataMember]
        [Display(Name = "20. Motivo Examen")]
        [Required(ErrorMessage = "El campo motivo examen es obligatorio.")]
        public string XID_TIPO_MOTIVO_EVA_LIC { get; set; }
        [DataMember]
        [Display(Name = "21. Especialidad")]
        [Required(ErrorMessage = "El campo especialidad es obligatorio.")]
        public string XID_TIPO_LICENCIA { get; set; }
        [DataMember]
        [Display(Name = "22. Clase")]
        [Required(ErrorMessage = "El campo clase es obligatorio.")]
        public string XID_TIPO_CLASE { get; set; }
        [DataMember]
        [Display(Name = "25. Distrito")]
        [Required(ErrorMessage = "El campo distrito es obligatorio.")]
        public string XID_DISTRITO_DOMICILIO { get; set; }
        [DataMember]
        [Display(Name = "98. Restricciones Médicas")]
        public string XID_RESTRICCION_MEDICA { get; set; }
        [DataMember]
        [Display(Name = "101. Nombre del Médico Evaluador")]
        public string XID_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public int ID_ESTADO_PACIENTE { get; set; }
        [DataMember]
        public string XID_ESTADO_PACIENTE { get; set; }
        [DataMember]
        public int ID_ADVERBIO { get; set; }
        [DataMember]
        public string XID_ADVERBIO { get; set; }
        [DataMember]
        public string DESC_FECHA_EXAMEN { get; set; }
        [DataMember]
        public string CENTRO_MEDICO { get; set; }
        [DataMember]
        public string NUMERO_GENERADO { get; set; }
        [DataMember]
        public string RESULTADO { get; set; }
        [DataMember]
        public bool FLG_FICHA_EXAMEN { get; set; }
        [DataMember]
        public string COMBO_GENERO { get; set; }    
        [DataMember]
        public string ID_TIPO_CENTRO_MEDICO { get; set; }
        [DataMember]
        public string XCODE { get; set; }
        [DataMember]
        public T_GENM_EVALUACION_CLINICA o_T_GENM_EVALUACION_CLINICA { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO> l_T_MAE_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        public List<T_MAE_NACIONALIDAD> l_T_MAE_NACIONALIDAD { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_ESTADO_CIVIL> l_T_MAE_TIPO_ESTADO_CIVIL { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_GENERO> l_T_MAE_TIPO_GENERO { get; set; }
        [DataMember]
        public List<T_GENM_DEPARTAMENTO> l_T_GENM_DEPARTAMENTO { get; set; }
        [DataMember]
        public List<T_GENM_DISTRITO> l_T_GENM_DISTRITO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_FISICO> l_T_MAE_TIPO_FISICO { get; set; }
        [DataMember]
        public List<T_MAE_COLOR_CABELLO> l_T_MAE_COLOR_CABELLO { get; set; }
        [DataMember]
        public List<T_MAE_COLOR_OJO> l_T_MAE_COLOR_OJO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_T_MAE_TIPO_MOTIVO_EVA_LIC { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_CLASE> l_T_MAE_TIPO_CLASE { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA { get; set; }
        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public List<T_MAE_ESTADO_PACIENTE> l_T_MAE_ESTADO_PACIENTE { get; set; }
        [DataMember]
        public List<T_MAE_ADVERBIO> l_T_MAE_ADVERBIO { get; set; }
        [DataMember]
        public List<T_MAE_ENFERMEDAD> l_T_MAE_ENFERMEDAD { get; set; }
        [DataMember]
        public List<T_MAE_RESTRICCION_MEDICA> l_T_MAE_RESTRICCION_MEDICA { get; set; }
        [DataMember]
        public List<T_GEND_FAMILIA_CLINICA> l_T_GEND_FAMILIA_CLINICA { get; set; }
        [DataMember]
        public List<T_GEND_ENFERMEDAD_FICHA> l_T_GEND_ENFERMEDAD_FICHA { get; set; }
        [DataMember]
        public List<T_GENM_PROVINCIA> l_T_GENM_PROVINCIA { get; set; }
        [DataMember]
        public List<T_GENM_DISTRITO> l_T_GENM_DISTRITO_DOMICILIO { get; set; }
        [DataMember]
        public List<T_MAE_TIPO_CENTRO_MEDICO> l_T_MAE_TIPO_CENTRO_MEDICO { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_EXAMINADOR { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_AUDITOR { get; set; }
        [DataMember]
        public bool FLG_PERFIL_MEDICO_DGAC { get; set; }
        [DataMember]
        public string SIGLA_CENTRO_MEDICO { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
    }
}