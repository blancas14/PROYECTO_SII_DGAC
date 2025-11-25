using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_FICHA_EXAMEN : BEPaginacion
    {
        [DataMember]
        public int ID_FICHA_EXAMEN { get; set; }
        [DataMember]
        public int ID_PERS_JUR_CENTRO_MED { get; set; }
        [DataMember]
        public int ID_LOCAL_MEDICO { get; set; }
        [DataMember]
        public string EVAL_NRO_FICHA { get; set; }
        [DataMember]
        public int ID_PACIENTE { get; set; }
        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }
        [DataMember]
        [Display(Name = "2. Número Documento")]
        [Required(ErrorMessage = "El campo número documento es obligatorio.")]
        public string NUMERO_DOCUMENTO { get; set; }
        [DataMember]
        [Display(Name = "3. Nombres")]
        [Required(ErrorMessage = "El campo nombres es obligatorio.")]
        public string NOMBRE { get; set; }
        [DataMember]
        [Display(Name = "4. Apellido Paterno")]
        [Required(ErrorMessage = "El campo apellido paterno es obligatorio.")]
        public string APELLIDO_PATERNO { get; set; }
        [DataMember]
        [Display(Name = "5. Apellido Materno")]
        public string APELLIDO_MATERNO { get; set; }    
        [DataMember]
        public int ID_NACIONALIDAD { get; set; }
        [DataMember]
        [Display(Name = "7. Fecha Nacimiento")]
        [Required(ErrorMessage = "El campo fecha nacimiento es obligatorio.")]
        public string FECHA_NACIMIENTO { get; set; }
        [DataMember]
        [Display(Name = "8. Edad")]
        public int EDAD { get; set; }
        [DataMember]
        public int ID_TIPO_GENERO { get; set; }
        [DataMember]
        public int ID_TIPO_ESTADO_CIVIL { get; set; }
        [DataMember]
        public int ID_TIPO_FISICO { get; set; }
        [DataMember]
        public int ID_COLOR_CABELLO { get; set; }
        [DataMember]
        public int ID_COLOR_OJO { get; set; }
        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }
        [DataMember]
        public string ID_PROVINCIA { get; set; }
        [DataMember]
        public string ID_DISTRITO { get; set; }
        [DataMember]
        [Display(Name = "17. Lugar de Nacimiento")]
        public string LUGAR_NACIMIENTO { get; set; }
        [DataMember]
        public string FLG_NACIDO_EXTRANJERO { get; set; }
        [DataMember]
        [Display(Name = "18. Número de Historia Clínica")]
        public string HISTORIA_CLINICA { get; set; }
        [DataMember]
        public string ANIO_CLINICA { get; set; }
        [DataMember]
        [Display(Name = "19. Fecha Examen")]
        [Required(ErrorMessage = "El campo fecha examen es obligatorio.")]
        public string FECHA_EXAMEN { get; set; }
        [DataMember]
        public int ID_TIPO_MOTIVO_EVA_LIC { get; set; }
        [DataMember]
        public int ID_TIPO_LICENCIA { get; set; }
        [DataMember]
        public int ID_TIPO_CLASE { get; set; }
        [DataMember]
        [Display(Name = "23. Fecha de Vencimiento")]
        [Required(ErrorMessage = "El campo fecha de vencimiento es obligatorio.")]
        public string FECHA_VENCIMIENTO { get; set; }
        [DataMember]
        [Display(Name = "24. Dirección")]
        [Required(ErrorMessage = "El campo dirección es obligatorio.")]
        public string DIRECCION { get; set; }
        [DataMember]
        public string ID_DISTRITO_DOMICILIO { get; set; }
        [DataMember]
        [Display(Name = "26. Teléfono")]
        public string TELEFONO { get; set; }
        [DataMember]
        [Display(Name = "27. Celular")]
        public string CELULAR { get; set; }    
        [DataMember]
        [Display(Name = "28. Teléfono de familiar más cercano")]
        [Required(ErrorMessage = "El campo distrito es obligatorio.")]
        public string TELEFONO_DOMICILIO { get; set; }
        [DataMember]
        [Display(Name = "29. Nombre de familiar más cercano (Según item 28)")]
        [Required(ErrorMessage = "El campo distrito es obligatorio.")]
        public string FAMILIAR_CERCANO { get; set; }
        [DataMember]
        [Display(Name = "32. Intolerancia a los medicamentos (Especificar)")]
        public string INTOLERANCIA_MEDICAMENTO { get; set; }
        [DataMember]
        [Display(Name = "33. Fecha de la última regla (Mujeres)")]
        public string FECHA_REGLA { get; set; }
        [DataMember]
        [Display(Name = "34. ¿Ha sido suspendido?")]
        public string FLG_SUSPENDIDO { get; set; }
        [DataMember]
        public string MOTIVO_SUSPENDIDO { get; set; }
        [DataMember]
        [Display(Name = "35. ¿Ha sido hospitalizado y/o intervenido quirurgicamente?")]
        public string FLG_HOSPITALIZADO { get; set; }
        [DataMember]
        public string MOTIVO_HOSPITALIZADO { get; set; }
        [DataMember]
        [Display(Name = "36. Si usted esta usando farmacos indicados o no indicados o medicina alternativa o tradicional")]
        public string OBS_FARMACO { get; set; }
        [DataMember]
        public int ID_RESTRICCION_MEDICA { get; set; }
        [DataMember]
        public string OBS_RESTRICCION { get; set; }
        [DataMember]
        [Display(Name = "99. ¿El examinado Ha sido declarado apto?")]
        public bool FLG_APTO { get; set; }
        [DataMember]
        public string MOTIVO_APTO { get; set; }
        [DataMember]
        [Display(Name = "100. Si no es Apto, indique los defectos que descalifican por número de numeral")]
        public string NUMERALES_NO_APTO { get; set; }
        [DataMember]
        public int ID_MEDICO_EVALUADOR { get; set; }
        [DataMember]
        public bool FLG_FICHA_INCOMPLETA { get; set; }
        [DataMember]
        public bool FLG_REVISADO_EXAM { get; set; }  
        [DataMember]
        public bool FLG_REVISADO_EVAL { get; set; }
        [DataMember]
        public bool FLG_CALIFICADO { get; set; }
        [DataMember]
        public bool FLG_CORRIGIENDO { get; set; }
        [DataMember]
        public bool FLG_EVALUACION_MAS_RECIENTE { get; set; }
        [DataMember]
        public bool FLG_DISPENSA_MEDICA { get; set; }
        [DataMember]
        public bool FLG_PERMIT_REV_OTRO_CENTRO_MED { get; set; }
        [DataMember]
        [Display(Name = "Activo")]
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