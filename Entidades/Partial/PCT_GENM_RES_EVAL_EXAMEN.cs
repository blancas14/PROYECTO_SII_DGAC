using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_RES_EVAL_EXAMEN
    {
        public T_GENM_RES_EVAL_EXAMEN(){}

        [DataMember]
        public string XID_NRO_EVAL_FICHA { get; set; }

        [DataMember]
        public string XID_PACIENTE { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_RES_EVAL_EXAMEN { get; set; }

        [DataMember]
        public string XFLG_EVALUACION { get; set; }

        [DataMember]
        public string XEVAL_NRO_FICHA { get; set; }

        [DataMember]
        [Display(Name = "Num. documento")]
        public string XNUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string XDES_TIP_LICENCIA { get; set; }

        [DataMember]
        public string XDES_TIP_MOT_EVA_LIC { get; set; }

        [DataMember]
        public string XDES_TIP_CLASE { get; set; }

        [DataMember]
        public string XDES_RESUL_EVAL { get; set; }

        [DataMember]
        [Display(Name = "Fecha Carga")]
        public string XFECHA_CARGA { get; set; }

        [DataMember]
        public string XNOMBRE_COMPLETO { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMETO { get; set; }

        [DataMember]
        public string XDESCRIPCION_SITUACION_ESTADO { get; set; }

        [DataMember]
        public string XESTADO_EVAL { get; set; }

        [DataMember]
        public string XNRO_LEGAJO { get; set; }

        [DataMember]
        public string XNRO_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XFECHA_VENCIMIENTO { get; set; }

        [DataMember]
        public string XFECHA_EVALUACION { get; set; }

        [DataMember]
        public string XDES_TIPO_DCOUMENTO { get; set; }

        [DataMember]
        public string XDES_NACIONALIDAD { get; set; }

        [DataMember]
        public string XID_TIPO_TRAMITE { get; set; }

        [DataMember]
        public string DES_TIPO_TRAMITE { get; set; }

        [DataMember]
        public string XFECHA_TRAMITE { get; set; }

        [DataMember]
        public string XNUMERO_CERTIFICADO { get; set; }

        [DataMember]
        public string XID_TIPO_MOTIVO_EVA_LIC { get; set; }

        [DataMember]
        public string XHORA_CARGA { get; set; }

        [DataMember]
        public string DES_LOCAL_MEDICO { get; set; }

        [DataMember]
        public string DESC_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string DESC_RESTRICCION_MEDICA { get; set; }
        
        [DataMember]
        public string DESC_TIPO_CENTRO_MEDICO { get; set; }

        [DataMember]
        public string DESC_MEDICO_EVALUADOR { get; set; }

        [DataMember]
        public string CARGO_MEDICO { get; set; }

        [DataMember]
        public string FIRMA_DOC { get; set; }

        [DataMember]
        public string NOMBRE_PACIENTE { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        public string XCODIGO { get; set; }

        #region DROPDOWNLIST
        public List<T_MAE_TIPO_DOCUMENTO> l_MAE_TIPO_DOCUMENTO { get; set; }

        public List<T_MAE_LOCAL_MEDICO> l_MAE_LOCAL_MEDICO { get; set; }

        public List<T_MAE_TIPO_MOTIVO_EVA_LIC> l_MAE_TIPO_MOTIVO_EVA_LIC { get; set; }

        public List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE { get; set; }

        public List<T_MAE_RESULTADO_EVALUACION> l_MAE_RESULTADO_EVALUACION { get; set; }
        #endregion

        #region PACIENTE
        [Display(Name = "Apellido Paterno")]
        public string PAC_APELLIDO_PATERNO { get; set; }

        [Display(Name = "Apellido Materno")]
        public string PAC_APELLIDO_MATERNO { get; set; }

        [Display(Name = "Nombres")]
        public string PAC_NOMBRES { get; set; }

        [Display(Name = "Fecha de Nacimiento")]
        public string PAC_FEC_NAC { get; set; }

        [Display(Name = "Grupo Sanguineo")]
        public string PAC_GRUPO_SANGUINEO { get; set; }
        #endregion
    }
}
