using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_GENM_INSPECCION_LN
    {
        public Dictionary<string, object> prd_inserta_Inspeccion(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_Inspeccion(oInspeccion);
        }
        public Dictionary<string, object> prd_actualiza_inspeccion(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_inspeccion(oInspeccion);
        }
        public string prd_dato_Id_Inspeccion(string Id_actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_dato_Id_Inspeccion(Id_actividad);
        }
        public T_GENM_INSPECCION prd_detalle_Inspeccion(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_detalle_Inspeccion(oInspeccion);
        }
        public List<T_GENM_DISCREPANCIA> prd_detalle_Discrepancias(string inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_detalle_Discrepancias(inspeccion);
        }
        public Dictionary<string, object> prd_create_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_create_orden_inspeccion(o_Actividad);
        }
        public Dictionary<string, object> prd_create_orden_inspeccion_no_prog(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_create_orden_inspeccion_no_prog(o_Actividad);
        }
        public Dictionary<string, object> prd_create_orde_inspec_no_prog_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_create_orde_inspec_no_prog_avsec(o_Actividad);
        }
        public Dictionary<string, object> prd_inserta_orden_inspec_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_orden_inspec_base(o_Actividad);
        }
        public string prd_dato_desc_Giro(string id_giro)
        {
            return new T_GENM_INSPECCION_DA().prd_dato_desc_Giro(id_giro);
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ins_ap_ae(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            return new T_GENM_INSPECCION_DA().prd_select_actividad_ins_ap_ae(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_activi_insp_avse_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCIUDAD = "")
        {
            return new T_GENM_INSPECCION_DA().prd_select_activi_insp_avse_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, ID_HABILITACION, XCIUDAD);
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aprob(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            return new T_GENM_INSPECCION_DA().prd_select_actividad_ds_aprob(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_act_instor_base_ap(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECCION = 0, int ID_TIPO_ACTIVIDAD_DS = 0, string ID_HABILITACION = "", string XId_Cooordinacion_Tecnica = "", string Id_Inspeccion_Base = "0")
        {
            return new T_GENM_INSPECCION_DA().prd_select_act_instor_base_ap(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, XGIRO, XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECCION, ID_HABILITACION, XId_Cooordinacion_Tecnica, Id_Inspeccion_Base);
        }

        public Dictionary<string, object> prd_actualiza_flg_validar(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_flg_validar(oInspeccion);
        }
        public Dictionary<string, object> prd_actualiza_flg_validar_Base(T_GENM_INSPECCION oInspeccion, string inspeccion_base)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_flg_validar_Base(oInspeccion, inspeccion_base);
        }
        public string prd_get_inspeccion_base(string XID_INSPECCION)
        {
            return new T_GENM_INSPECCION_DA().prd_get_inspeccion_base(XID_INSPECCION);
        }
        public Dictionary<string, object> prd_inserta_hist_plan_vigi_DS(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_hist_plan_vigi_DS(oInspeccion);
        }
        public Dictionary<string, object> prd_inserta_hist_pvigi_base_DS(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_hist_pvigi_base_DS(oInspeccion);
        }
        public Dictionary<string, object> prd_inserta_hist_pvi_bas_comp(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_hist_pvi_bas_comp(oInspeccion);
        }
        public Dictionary<string, object> prd_update_baja_inspector(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_update_baja_inspector(oInspeccion);
        }
        public Dictionary<string, object> prd_eliminar_inspeccion(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_eliminar_inspeccion(o_Genm_Inspeccion);
        }
        public List<T_GENM_INSPECCION> prd_select_lista_inspeccion(string txtPersona_Juridica, string txtMes, string txtAnio, int id_cordinacion_tecnica, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_INSPECCION_DA().prd_select_lista_inspeccion(txtPersona_Juridica, txtMes, txtAnio, id_cordinacion_tecnica, NumPag, CantRegxPag);
        }
        public List<T_GENM_INSPECCION> prd_sel_lista_det_inspeccion(string txtPersona_Juridica, string txtMes, string txtAnio, string txtTipoInspeccion, string objDireccionCoordinacion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_INSPECCION_DA().prd_sel_lista_det_inspeccion(txtPersona_Juridica, txtMes, txtAnio, txtTipoInspeccion, objDireccionCoordinacion, NumPag, CantRegxPag);
        }
        public List<T_GENM_INSPECCION> prd_detalle_tipo_inspeccion(string In_Tipo_Actividad_DS, string In_Ciudad, string In_Persona_Juridica, string In_Giro, string In_Habilitacion, string In_Inspector, string In_Ano, string In_Mes)
        {
            return new T_GENM_INSPECCION_DA().prd_detalle_tipo_inspeccion(In_Tipo_Actividad_DS, In_Ciudad, In_Persona_Juridica, In_Giro, In_Habilitacion, In_Inspector, In_Ano, In_Mes);
        }
        public Dictionary<string, object> prd_actualiza_flg_valid_avs(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_flg_valid_avs(oInspeccion);
        }
        public bool prd_get_inspeccion_levantada(string In_Id_Actividad_DS)
        {
            return new T_GENM_INSPECCION_DA().prd_get_inspeccion_levantada(In_Id_Actividad_DS);
        }
        public List<T_GENM_DISCREPANCIA> prd_det_discrepancia_avsec(string In_Oficio_Inspeccion, string In_Tipo_Inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_det_discrepancia_avsec(In_Oficio_Inspeccion, In_Tipo_Inspeccion);
        }
        public Dictionary<string, object> prd_inserta_orden_insp_airope(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_orden_insp_airope(o_Actividad);
        }
        public Dictionary<string, object> prd_inserta_inspeccion_total(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_inserta_inspeccion_total(oInspeccion);
        }
        public Dictionary<string, object> prd_actualiza_inspeccion_total(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_actualiza_inspeccion_total(oInspeccion);
        }
        public List<T_GENM_INSPECCION> prd_det_inspeccion_avsec(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_det_inspeccion_avsec(oInspeccion);
        }
        public List<T_GENM_DISCREPANCIA> prd_get_insp_reitera_avsec(string In_Oficio_Inspeccion, string In_Tipo_Inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_get_insp_reitera_avsec(In_Oficio_Inspeccion, In_Tipo_Inspeccion);
        }
        public List<T_GENM_DISCREPANCIA> prd_det_discrepancia_lista_dsa(string inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_det_discrepancia_lista_dsa(inspeccion);
        }
        public Dictionary<string, object> prd_update_flg_valid_avs(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_update_flg_valid_avs(oInspeccion);
        }
        public string prd_valida_lista(int In_Id_Tipo_Inspeccion, int In_Id_Mes, int In_Id_CT)
        {
            return new T_GENM_INSPECCION_DA().prd_valida_lista(In_Id_Tipo_Inspeccion, In_Id_Mes, In_Id_CT);
        }
        public List<T_GENM_DISCREPANCIA> prd_detalle_observacion(string inspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_detalle_observacion(inspeccion);
        }
        public T_GENM_INSPECCION prd_det_complementaria(string XID_ACTIVIDAD)
        {
            return new T_GENM_INSPECCION_DA().prd_det_complementaria(XID_ACTIVIDAD);
        }
        public Dictionary<string, object> prd_update_complementaria(T_GENM_INSPECCION oInspeccion)
        {
            return new T_GENM_INSPECCION_DA().prd_update_complementaria(oInspeccion);
        }

    }
}
