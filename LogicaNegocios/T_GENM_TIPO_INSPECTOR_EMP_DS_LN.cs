using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_TIPO_INSPECTOR_EMP_DS_LN
    {
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_pag_tip_ins_emp_ds(string txtRazonSocial, string txtInspector, string txtTipoInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_pag_tip_ins_emp_ds(txtRazonSocial, txtInspector, txtTipoInspector, NumPag, CantRegxPag);
        }
        public T_GENM_TIPO_INSPECTOR_EMP_DS prd_detalle_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_detalle_tip_ins_emp_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_inserta_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_inserta_tip_ins_emp_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_actualiza_tip_ins_emp_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_actualiza_tip_ins_emp_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_tip_ins_emp_ds(string TIPOINSPECTORDS, string INSPECTOR, string objAnio)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_tip_ins_emp_ds(TIPOINSPECTORDS, INSPECTOR, objAnio);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_pag_inspectores(string txtInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_pag_inspectores(txtInspector, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_insert_tip_ins_emp_ds_xml(XElement xEleTipInsEmpDS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_insert_tip_ins_emp_ds_xml(xEleTipInsEmpDS);
        }
        public Dictionary<string, object> prd_insert_inspect_coordi_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_insert_inspect_coordi_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_inserta_tip_ins_emp_avs_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_inserta_tip_ins_emp_avs_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_actual_tip_ins_emp_avs_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_actual_tip_ins_emp_avs_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_tip_ins_emp_ds_air_ope(string TIPOINSPECTORDS, string INSPECTOR, string In_Anio)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_tip_ins_emp_ds_air_ope(TIPOINSPECTORDS, INSPECTOR, In_Anio);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_sel_det_tpins_emp_air_ope(string TIPOINSPECTORDS, string INSPECTOR, string PERSONA_JURIDICA, string In_Anio)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_det_tpins_emp_air_ope(TIPOINSPECTORDS, INSPECTOR, PERSONA_JURIDICA, In_Anio);
        }
        public Dictionary<string, object> prd_insert_tip_ins_air_ope_xml(XElement xEleTipInsEmpDS, string fech_inicio, string fech_fin)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_insert_tip_ins_air_ope_xml(xEleTipInsEmpDS, fech_inicio, fech_fin);
        }
        public Dictionary<string, object> prd_delete_tp_insp_air_ope_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_delete_tp_insp_air_ope_ds(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_inserta_tp_ins_emp_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_inserta_tp_ins_emp_air_ope(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public T_GENM_TIPO_INSPECTOR_EMP_DS prd_sel_det_emp_air_ope_ds(T_GENM_TIPO_INSPECTOR_EMP_DS o_T_GENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_sel_det_emp_air_ope_ds(o_T_GENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_actualiza_tip_ins_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_actualiza_tip_ins_air_ope(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public Dictionary<string, object> prd_delete_tip_ins_air_ope(T_GENM_TIPO_INSPECTOR_EMP_DS o_TGENM_TIPO_INSPECTOR_EMP_DS)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_delete_tip_ins_air_ope(o_TGENM_TIPO_INSPECTOR_EMP_DS);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_inspector_rai(int Id_Datos_Rai, int Id_CT)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_get_inspector_rai(Id_Datos_Rai, Id_CT);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_otro_inspector_rai(int Id_CT)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_get_otro_inspector_rai( Id_CT);
        }
        public List<T_GENM_TIPO_INSPECTOR_EMP_DS> prd_get_data_inspector_rai(int Id_Datos_Rai, int Id_CT)
        {
            return new T_GENM_TIPO_INSPECTOR_EMP_DS_DA().prd_get_data_inspector_rai(Id_Datos_Rai, Id_CT);
        }
    }
}
