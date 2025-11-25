using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PLAN_VIGILANCIA_DS
    {
        public T_GENM_PLAN_VIGILANCIA_DS() { }

        public T_GENM_PLAN_VIGILANCIA_DS(IDataReader reader)
        {
            this.ID_PLAN_VIGILANCIA_DS = DataUtil.ObjectToInt32(reader["ID_PLAN_VIGILANCIA_DS"]);
            this.DESCRIPCION = DataUtil.ObjectToString(reader["DESCRIPCION"]);
        }
        [Required(ErrorMessage = "Debe seleccionar el año")]
        public string XID_ANO { get; set; }
        public string DESCRIPCION_ANO { get; set; }
        public string DESCRIPCION_ESTADO { get; set; }
        public string XFLG_ESTADO { get; set; }

        public string XID_DIRECCION_COORDINACION { get; set; }
        [Required(ErrorMessage = "Debe seleccionar el estado")]
        public string XID_ESTADO_PLANVIGILANCIA_DS { get; set; }
        public string XID_PLAN_VIGILANCIA_DS { get; set; }
        public string XID_GIRO { get; set; }
        public string XID_PERSONA_JURIDICA { get; set; }
        [Display(Name = "Fecha Limite Modificación")]
        [Required(ErrorMessage = "Debe ingresar la fecha limite de modificación")]
        public string XFECHA_LIMITE_MODIFICACION { get; set; }

        public List<T_MAE_ESTADO_PLANVIGILANCIA_DS> l_T_Mae_Estado_PlanVigilancia_DS { get; set; }

        public List<T_MAE_ANO> l_T_Mae_Ano { get; set; }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual { get; set; }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Gir_Hab_PerJur { get; set; }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Tip_Ins_Tip_Act { get; set; }

        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector { get; set; }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Tipo_Inspector_Emp { get; set; }

        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_Genm_Asignacion_Inspectores { get; set; }

        public List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion { get; set; }

        public List<T_GENM_GIRO> l_T_Genm_Giro { get; set; }

        public List<T_GENM_CIUDAD> l_T_Genm_Ciudad { get; set; }

        public List<T_GENM_HABILITACION> l_T_Genm_Habilitacion { get; set; }

        public List<T_GENM_HABILITACION> l_T_Genm_HabilitacionGiro { get; set; }

        public List<T_GENM_HABILITACION> l_Gend_Coorditec_Giro { get; set; }

        public List<T_MAE_AERODROMO> l_T_Mae_Aerodromo { get; set; }

        public List<T_GENM_INSPECCION> l_T_Genm_Inspeccion { get; set; }

        public List<T_MAE_MES> l_T_Mae_Mes { get; set; }

        public List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica { get; set; }

        public List<T_GENM_COORDINACION_TECNICA> l_T_Genm_Coordinacion_Tecnica { get; set; }

        public List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_Anual { get; set; }

        public List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento { get; set; }

        public List<T_GENM_PROVINCIA> l_T_Genm_Provincia { get; set; }

        public List<T_GENM_DISTRITO> l_T_Genm_Distrito { get; set; }

        public string XDEPARTAMENTO { get; set; }

        public string XPROVINCIA { get; set; }

        public string XAERODROMO { get; set; }
        public string XHELIPUERTO { get; set; }
        public string XCIUDAD { get; set; }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> l_T_Mae_Tipo_Actividad_DS { get; set; }

        public List<T_GENM_PLAN_VIGILANCIA_DS> l_Plan_Vigilancia { get; set; }

        public List<T_MAE_TIPO_INSPECTOR_DS> l_Mae_Tipo_Inspector_Ds { get; set; }

        public List<T_GENM_CERTIFICACION> l_T_Genm_Certificacion { get; set; }

        public List<T_GEND_ACTIVIDAD_DS> l_T_Gend_Actividad { get; set; }

        public int ID_MES { get; set; }

        public List<T_GENM_OFICIO_INSPECCION> l_T_Genm_Oficio_Inspeccion { get; set; }
                
        public List<T_GENM_DISCREPANCIA> l_T_Genm_Discrepancia { get; set; }

        public List<T_GEND_OFICIO_DISCREPANCIA> l_T_Gend_Oficio_Discrepancia { get; set; }

        public List<T_GENM_INSPECTOR> l_T_Genm_Inspector_Base { get; set; }

        public List<T_GENM_INSPECTOR> l_T_Genm_Otro_Inspector_Base { get; set; }

        public int ID_COORDINACION_TECNICA { get; set; }

        public List<T_GEND_COORDINACIONTEC_GIRO> l_T_Genm_Coordinacion_Tecnica_Giro { get; set; }

        public List<T_GEND_COORDITECGIRO_TIPINSPEC> l_T_Genm_CT_Giro_Tip_Insp { get; set; }

        public string DES_CT { get; set; }

        public List<string> XGIRO { get; set; }

        public List<T_GENM_DISCREPANCIA> l_T_Genm_Discrepancia_Inspeccion { get; set; }

        [DataMember]
        public List<BEIndiceCumplimiento> l_T_Genm_Indice_General { get; set; }

        [DataMember]
        public List<BEIndiceCumplimiento> l_T_Genm_Indice_Detallado { get; set; }

        public string NUMERO_OFICIOS { get; set; }

        public List<T_MAE_TIPO_INSPECTOR> l_T_Mae_Tipo_Inspector { get; set; }

        public List<BEGrafico> l_BEGrafico { get; set; }

        [DataMember]
        public int TOTAL_INSP_CON_DIS { get; set; }

        [DataMember]
        public int TOTAL_INSP_SIN_DIS { get; set; }

        [DataMember]
        public string TOTAL_CUMPLIDO { get; set; }

        [DataMember]
        public string TOTAL_MES { get; set; }

        [DataMember]
        public string TOTAL_POR_CUMPLIR { get; set; }

        [DataMember]
        public string TOTAL_NO_PROGRAMADA { get; set; }

        [DataMember]
        public int CUMPLIDO_TOTAL { get; set; }

        [DataMember]
        public int POR_CUMPLIR_TOTAL { get; set; }

        [DataMember]
        public int NO_PROGRAMADAS_TOTAL { get; set; }

        [DataMember]
        public int CUMPLIDO_NO_PROGRAMADAS_TOTAL { get; set; }

        [DataMember]
        public int PLANIFICADO_TOTAL { get; set; }

        [DataMember]
        public string PORC_PLANIFICADA_CUMPLIDO { get; set; }

        [DataMember]
        public string PORC_PLANIFICADA_POR_CUMPLIR { get; set; }

        [DataMember]
        public string PORC_INSP_CON_DIS { get; set; }

        [DataMember]
        public string PORC_INSP_SIN_DIS { get; set; }

        [DataMember]
        public int MAX_VALOR { get; set; }

        public List<T_MAE_CIERRE_PV> l_T_Mae_Cierre { get; set; }

    }
}
