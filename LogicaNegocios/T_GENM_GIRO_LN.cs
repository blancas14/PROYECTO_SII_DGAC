using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_GIRO_LN
    {
        public List<T_GENM_GIRO> prd_select_giro()
        {
            return new T_GENM_GIRO_DA().prd_select_giro();
        }

        //public List<T_GENM_GIRO> prd_pagina_giro(string Filtro, int NumPag, int CantRegxPag)
        //{
        //    return new T_GENM_GIRO_DA().prd_pagina_giro(Filtro, NumPag, CantRegxPag);
        //}

        public List<T_GENM_GIRO> prd_pagina_giro(string DESCRIPCION)
        {
            return new T_GENM_GIRO_DA().prd_pagina_giro(DESCRIPCION);
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion2()
        {
            return new T_GENM_GIRO_DA().prd_select_coordinacion2();
        }

        public T_GENM_GIRO prd_get_giro(int ID_GIRO)
        {
            return new T_GENM_GIRO_DA().prd_get_giro(ID_GIRO);
        }

        //public Dictionary<string, object> prd_inserta_giro(T_GENM_GIRO o_T_GENM_GIRO)
        //{
        //    return new T_GENM_GIRO_DA().prd_inserta_giro(o_T_GENM_GIRO);
        //}

        //public Dictionary<string, object> prd_actualiza_giro(T_GENM_GIRO o_T_GENM_GIRO)
        //{
        //    return new T_GENM_GIRO_DA().prd_actualiza_giro(o_T_GENM_GIRO);
        //}

        public Dictionary<string, object> prd_update_giro(T_GENM_GIRO Giro)
        {
            return new T_GENM_GIRO_DA().prd_update_giro(Giro);
        }

        public Dictionary<string, object> prd_create_giro(T_GENM_GIRO Giro)
        {
            return new T_GENM_GIRO_DA().prd_create_giro(Giro);
        }

        public List<int> prd_select_coordinacion_x_giro(int ID_GIRO)
        {
            return new T_GENM_GIRO_DA().prd_select_coordinacion_x_giro(ID_GIRO);
        }
        public List<T_GENM_GIRO> prd_select_coord_x_giro_habil(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_GIRO_DA().prd_select_coord_x_giro_habil(In_Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_navega(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_navega(In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_asoci_per_jur_avsec(In_Id_Ciudad, In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec_na(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_TipoAutorizacion = 0, int In_Id_Estado_Vigente = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_asoci_per_jur_avsec_na(In_Id_Ciudad, In_Id_Giro, In_Id_Habilitacion, In_Id_TipoAutorizacion, In_Id_Estado_Vigente);
        }
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_asoci_per_jur_avsec_au(int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_TipoAutorizacion = 0, int In_Id_Estado_Vigente = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_asoci_per_jur_avsec_au(In_Id_Ciudad, In_Id_Giro, In_Id_Habilitacion, In_Id_TipoAutorizacion, In_Id_Estado_Vigente);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro(In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero_ins(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_aero_ins(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_ae_inspec(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_ae_inspec(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ins(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion, int In_Id_Estado_Vigente, int In_Id_TipoAutorizacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_auto_ins(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aerodromo(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_aerodromo(In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aerodromoReporte(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_aerodromoReporte(In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip_ae(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Persona_Juridica = 0, string In_Id_Aerodromo = "", string In_Id_Helipuerto = "")
        {
            return new T_GENM_GIRO_DA().prd_sel_per_aerodromo_helip_ae(In_Id_Giro, In_Id_Habilitacion, In_Id_Persona_Juridica, In_Id_Aerodromo, In_Id_Helipuerto);
        }
        public List<T_MAE_AERODROMO> prd_sel_per_aero_helip_ae(int In_Id_Giro, int In_Id_Habilitacion = 0, string In_Id_Persona_Juridica = "")
        {
            return new T_GENM_GIRO_DA().prd_sel_per_aero_helip_ae(In_Id_Giro, In_Id_Habilitacion, In_Id_Persona_Juridica);
        }
        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Persona_Juridica = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_aerodromo_helip(In_Id_Giro, In_Id_Habilitacion, In_Id_Persona_Juridica);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_aerodromo_helip_Reporte(string In_Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_aerodromo_helip_Reporte(In_Id_Persona_Juridica);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero(int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_aero(In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_aerodromo(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_auto_aerodromo(In_Id_Giro, In_Id_Habilitacion, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public string prd_sel_per_cer_giro_auto_aerodromo_string(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_auto_aerodromo_string(In_Id_Giro, In_Id_Habilitacion, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto(int In_Id_Giro, int In_Id_Habilitacion = 0, int In_Id_Estado_Vigente = 0, int In_Id_TipoAutorizacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_auto(In_Id_Giro, In_Id_Habilitacion, In_Id_Estado_Vigente,In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav_insp(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_nav_insp(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ae_i(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion, int In_Id_Estado_Vigente, int In_Id_TipoAutorizacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_auto_ae_i(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion, In_Id_Estado_Vigente, In_Id_TipoAutorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_inspec(string In_Id_Giro, string In_Id_Inspector, string In_Ano, string In_Id_Habilitacion)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_cer_giro_inspec(In_Id_Giro, In_Id_Inspector, In_Ano, In_Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_valid_per_fec_inspec(string In_Id_Inspector, string In_Ano, string In_Id_Mes, string In_Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_valid_per_fec_inspec(In_Id_Inspector, In_Ano, In_Id_Mes, In_Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_select_giro_x_coordinacion(int ID_COORDINACION_TECNICA)
        {
            return new T_GENM_GIRO_DA().prd_select_giro_x_coordinacion(ID_COORDINACION_TECNICA);
        }
        public List<T_GENM_GIRO> prd_sel_giro_habi_perj(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_habi_perj(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA);
        }
        public List<string> prd_sel_giro_habil_coord(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string XID_TIPO_INSPECTOR_DS, string XID_INSPECTOR)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_habil_coord(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA, XID_TIPO_INSPECTOR_DS,XID_INSPECTOR);
        }
        public List<T_GENM_GIRO> prd_sel_giro_habi_per_j(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string Anio)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_habi_per_j(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA, Anio);
        }
        public List<T_GENM_GIRO> prd_sel_gir_hab_per_insp( string XID_PERSONA_JURIDICA, int ID_COORDINACION_TECNICA, string ID_INSPECTOR, string ANO)
        {
            return new T_GENM_GIRO_DA().prd_sel_gir_hab_per_insp(XID_PERSONA_JURIDICA, ID_COORDINACION_TECNICA, ID_INSPECTOR, ANO);
        }
        public List<T_GENM_GIRO> prd_sel_coor_x_gir_hab_aero(int Id_Coordinacion_Tecnica, int Id_Inspector, List<int> ID_TIPO_AUTORIZACION, string Id_Ano)
        {
            return new T_GENM_GIRO_DA().prd_sel_coor_x_gir_hab_aero(Id_Coordinacion_Tecnica, Id_Inspector, ID_TIPO_AUTORIZACION, Id_Ano);
        }
        public List<T_MAE_AERODROMO> prd_sel_per_aerodromo_helip_ae(int In_Id_Persona_Juridica , string XID_AERODROMO, string XID_HELIPUERTO)
        {
            return new T_GENM_GIRO_DA().prd_sel_per_aerodromo_helip_ae(In_Id_Persona_Juridica, XID_AERODROMO, XID_HELIPUERTO);
        }
        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica, int Id_Inspector)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_plan_vigi_cumpl(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica, Id_Inspector);
        }
        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_GIRO> prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac_Inspector(int In_Id_Plan_Vigilancia, int In_Id_Coordinacion_Tecnica, int In_Id_Inspector)
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_plan_vigi_cumpl_Aerodro_Navegac_Inspector(In_Id_Plan_Vigilancia, In_Id_Coordinacion_Tecnica, In_Id_Inspector);
        }
        public List<T_GENM_GIRO> prd_get_Giro_Plan_Vig(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            return new T_GENM_GIRO_DA().prd_get_Giro_Plan_Vig(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes, Id_Inspector);
        }
        public List<T_GENM_GIRO> prd_sel_girhab_per_int(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA, string Anio)
        {
            return new T_GENM_GIRO_DA().prd_sel_girhab_per_int(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA, Anio);
        }
        public List<T_GENM_GIRO> prd_sel_girhab_perj_int(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_GIRO_DA().prd_sel_girhab_perj_int(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA);
        }
        public List<T_GENM_GIRO> prd_sel_gi_ha_pj_ins_int(string XID_PERSONA_JURIDICA, int ID_COORDINACION_TECNICA, string ID_INSPECTOR, string ANO)
        {
            return new T_GENM_GIRO_DA().prd_sel_gi_ha_pj_ins_int(XID_PERSONA_JURIDICA, ID_COORDINACION_TECNICA, ID_INSPECTOR, ANO);
        }
        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_sel_pj_avsec_inter(int ID_COORDINACION_TECNICA, int In_Id_Ciudad, int In_Id_Giro, int In_Id_Habilitacion = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_pj_avsec_inter(ID_COORDINACION_TECNICA, In_Id_Ciudad, In_Id_Giro, In_Id_Habilitacion);
        }
        public List<T_GENM_GIRO> prd_get_giro_vig_baja(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_vig_baja(Id_Plan_Vigilancia, Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_sel_gir_sus_pv(string Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_sel_gir_sus_pv( Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_sel_giro_cert()
        {
            return new T_GENM_GIRO_DA().prd_sel_giro_cert();
        }
        public List<T_GENM_GIRO> prd_get_Giro_PV_Total(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_Giro_PV_Total(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_sel_coor_x_gir_hab_aero_insp(int Id_Coordinacion_Tecnica, int Id_Inspector, List<int> ID_TIPO_AUTORIZACION, string Id_Ano)
        {
            return new T_GENM_GIRO_DA().prd_sel_coor_x_gir_hab_aero_insp(Id_Coordinacion_Tecnica, Id_Inspector, ID_TIPO_AUTORIZACION, Id_Ano);
        }
        public List<T_GENM_GIRO> prd_get_Giro_PV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_Giro_PV(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_get_Giro_Avsec_PV(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad)
        {
            return new T_GENM_GIRO_DA().prd_get_Giro_Avsec_PV(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad);
        }
        public List<T_GENM_GIRO> prd_get_giro_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_nav_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_get_Giro_Planifi_Vig(string Id_Coordinacion_Tecnica, string Id_Plan_Vigilancia, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_Giro_Planifi_Vig(Id_Coordinacion_Tecnica, Id_Plan_Vigilancia, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_get_giro_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_get_giro_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes);
        }
        public List<T_GENM_GIRO> prd_Select_Giro_Area(string DESCRIPCION)
        {
            return new T_GENM_GIRO_DA().prd_Select_Giro_Area(DESCRIPCION);
        }
        public List<T_GENM_GIRO> prd_rpt_giro_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_rpt_giro_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_lista_giro_pj(string Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_lista_giro_pj(Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_lista_giro_pjE(string Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_lista_giro_pjE(Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_get_giro_ic(string Id_Plan_Vigilancia)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_ic(Id_Plan_Vigilancia);
        }
        public List<T_GENM_GIRO> prd_get_giro_ct(string Id_Coordinacion_Tecnica)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_ct(Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_GIRO> prd_giro_avsec(int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_GIRO_DA().prd_giro_avsec(Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_GIRO> prd_get_giro_masivo(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_masivo(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Planificado, Id_Estado_Programado);
        }
        public List<T_GENM_GIRO> prd_get_giro_aprobado(string Id_Plan_Vigilancia, string Id_Mes, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Aprobado, Id_Estado_Programado);
        }
        public List<T_MAE_AERODROMO> prd_sel_insp_aero_helip_ae(int Id_Inspector,  string Id_Plan_Vigilancia = "", string Id_Persona_Juridica = "")
        {
            return new T_GENM_GIRO_DA().prd_sel_insp_aero_helip_ae(Id_Inspector, Id_Plan_Vigilancia, Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_get_emp_giro_ds(int Id_Inspector, string Id_Giro)
        {
            return new T_GENM_GIRO_DA().prd_get_emp_giro_ds(Id_Inspector, Id_Giro);
        }
        public List<T_GENM_GIRO> prd_get_giro_ide(int In_Lista_Verificacion, int In_Tipo_Actividad, int In_Tipo_Inspeccion)
        {
            return new T_GENM_GIRO_DA().prd_get_giro_ide(In_Lista_Verificacion, In_Tipo_Actividad, In_Tipo_Inspeccion);
        }
        public List<T_GENM_GIRO> prd_get_coord_x_giro_habil(int ID_COORDINACION_TECNICA, string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_GIRO_DA().prd_get_coord_x_giro_habil(ID_COORDINACION_TECNICA, XID_PERSONA_JURIDICA);
        }

        public List<T_GENM_GIRO> prd_get_autorizacion_giro(string XID_PERSONA_JURIDICA)
        {
            return new T_GENM_GIRO_DA().prd_get_autorizacion_giro(XID_PERSONA_JURIDICA);
        }
        public List<T_MAE_AERODROMO> prd_sel_aerodromo_medico(int In_Id_Persona_Juridica = 0)
        {
            return new T_GENM_GIRO_DA().prd_sel_aerodromo_medico(In_Id_Persona_Juridica);
        }

        public List<T_GENM_GIRO> prd_list_coord_x_giro_habil(int ID_COORDINACION_TECNICA, List<int> Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_list_coord_x_giro_habil(ID_COORDINACION_TECNICA, Id_Persona_Juridica);
        }
        public List<T_GENM_GIRO> prd_lista_autorizacion_giro(List<int> Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_lista_autorizacion_giro(Id_Persona_Juridica);
        }
        public List<T_MAE_AERODROMO> prd_lista_aerodromo_medico(List<int> Id_Persona_Juridica)
        {
            return new T_GENM_GIRO_DA().prd_lista_aerodromo_medico(Id_Persona_Juridica);
        }

    }
}
