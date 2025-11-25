using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INSPECCION_LN
    {

        public List<T_MAE_TIPO_INSPECCION> prd_pagina_tipos(int page, int pageSize, string DESCRIPCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_pagina_tipos(page, pageSize, DESCRIPCION);
        }

        public T_MAE_TIPO_INSPECCION prd_get_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_get_tipo_inspeccion(ID_TIPO_INSPECCION);
        }

        public Dictionary<string, object> prd_create_tipo_inspeccion(T_MAE_TIPO_INSPECCION o_TipoInspeccion)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_create_tipo_inspeccion(o_TipoInspeccion);
        }

        public Dictionary<string, object> prd_update_tipo_inspeccion(T_MAE_TIPO_INSPECCION o_TipoInspeccion)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_update_tipo_inspeccion(o_TipoInspeccion);
        }

        public List<int> prd_select_coordinacion_x_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_select_coordinacion_x_tipo_inspeccion(ID_TIPO_INSPECCION);
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_x_giro(int ID_GIRO)
        {
            return new T_GENM_HABILITACION_DA().prd_select_coordinacion_x_giro(ID_GIRO);
        }

        public List<int> prd_select_motivo_x_tipo_inspeccion(int ID_TIPO_INSPECCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_select_motivo_x_tipo_inspeccion(ID_TIPO_INSPECCION);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_plan_vigilancia(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tip_ins_x_plan_vig_avsec(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_CIUDAD ,int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_ins_x_plan_vig_avsec(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_CIUDAD, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }
        public int prd_tipo_insp_x_plan_vigi_cont(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_insp_x_plan_vigi_cont(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, ID_AERODROMO, ID_HELIPUERTO);
        }
        public int prd_tipo_insp_x_plan_cont_avse(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string XCIUDAD)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_insp_x_plan_cont_avse(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, XCIUDAD);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_planificar(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_insp_x_planificar(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tip_ins_cordi(string COORDINACION_TEC, string Motivo_inspeccion, int ID_GIRO)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_lista_tip_ins_cordi(COORDINACION_TEC, Motivo_inspeccion, ID_GIRO);
        }
        public List<int> prd_lista_giro_x_tpinspeccion(int ID_TIPO_INSPECCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_lista_giro_x_tpinspeccion(ID_TIPO_INSPECCION);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tip_ins_x_planifi_avsec(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_ins_x_planifi_avsec(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, XIdCiudad);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_sel_giro_x_tip_inspeccion(int Id_Coordinacion_Tecnica, string XIDGIRO)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_sel_giro_x_tip_inspeccion(Id_Coordinacion_Tecnica, XIDGIRO);
        }


        public List<T_MAE_TIPO_INSPECCION> prd_get_TInspec_Plan_Vig(string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector, string Id_Giro, string Id_Habilitacion)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_get_TInspec_Plan_Vig(Id_Plan_Vigilancia, Id_Mes, Id_Inspector, Id_Giro, Id_Habilitacion);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tipo_insp_x_avse_pvm(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_insp_x_avse_pvm(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, XIdCiudad);
        }

        public int prd_tipo_plan_cont_avse_x_insp(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string XCIUDAD, int ID_INSPECTOR)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tipo_plan_cont_avse_x_insp(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, XCIUDAD, ID_INSPECTOR);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_plan_avsec_x_ins(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, string XIdCiudad, int ID_INSPECTOR)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_plan_avsec_x_ins(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, XIdCiudad, ID_INSPECTOR);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_get_tip_inspec_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_get_tip_inspec_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion);
        }

        public int prd_plan_cont_airope_x_insp(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, int ID_INSPECTOR)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_plan_cont_airope_x_insp(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, ID_INSPECTOR);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_tip_plan_airope_x_ins(string XID_PLAN_VIGILANCIA_DS, string XIdGiro, string XIdPersonaJuridica, string XID_ANO, int ID_MES, string XIdHabilitacion, int ID_INSPECTOR)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_plan_airope_x_ins(XID_PLAN_VIGILANCIA_DS, XIdGiro, XIdPersonaJuridica, XID_ANO, ID_MES, XIdHabilitacion, ID_INSPECTOR);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_rpt_tip_insp_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_rpt_tip_insp_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro, Id_Habilitacion);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_pj_nav_tip_insp_dis(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_pj_nav_tip_insp_dis(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Aerodromo);
        }

        public List<T_MAE_TIPO_INSPECCION> prd_lista_tipo_inspeccion()
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_lista_tipo_inspeccion();
        }

        public T_MAE_TIPO_INSPECCION prd_lista_giro_ct(string ID_TIPO_INSPECCION)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_lista_giro_ct(ID_TIPO_INSPECCION);
        }
        public int prd_inspector_plan_vigi_cont(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO, int ID_INSPECTOR)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_inspector_plan_vigi_cont(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, ID_AERODROMO, ID_HELIPUERTO, ID_INSPECTOR);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_inspec_tipinsp_planifica(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_INSPECTOR = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_inspec_tipinsp_planifica(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_INSPECTOR);
        }
        public int prd_t_insp_x_pv_cont_air_ope(string XID_PLAN_VIGILANCIA_DS, string ID_GIRO, string ID_PERSONA_JURIDICA, string ID_HABILITACION, string XID_ANO, int ID_MES, string ID_AERODROMO, string ID_HELIPUERTO, int ID_USUARIO)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_t_insp_x_pv_cont_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, ID_HABILITACION, XID_ANO, ID_MES, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_planif_air_ope(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_insp_x_planif_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_pv_air_ope(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_insp_x_pv_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_lista_tipo_insp_ct(int In_Coordinacion_Tecnica)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_lista_tipo_insp_ct(In_Coordinacion_Tecnica);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_get_tipo_insp_ide(int In_Lista_Verificacion, int In_Tipo_Actividad)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_get_tipo_insp_ide(In_Lista_Verificacion, In_Tipo_Actividad);
        }
        public List<T_MAE_TIPO_INSPECCION> prd_tip_insp_x_pv_finaciero(string XID_PLAN_VIGILANCIA_DS, int ID_GIRO, int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, int ID_HABILITACION = 0, int ID_AERODROMO = 0, int ID_HELIPUERTO = 0, int ID_USUARIO = 0)
        {
            return new T_MAE_TIPO_INSPECCION_DA().prd_tip_insp_x_pv_finaciero(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
        }
    }
}
