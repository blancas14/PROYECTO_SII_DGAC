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
    public class T_GENM_INSPECTOR_LN
    {
        /*
        public List<T_GENM_INSPECTOR> prd_select_inspectores(string txtNombres, string txtApePaterno, string txtApeMaterno, string txtNro)
        {
            return new T_GENM_INSPECTOR_DA().prd_select_inspectores(txtNombres, txtApePaterno, txtApeMaterno, txtNro);
        }
        */
        public List<BEAutocomplete> prd_lista_inspectores(string CRITERIO)
        {
            return new T_GENM_INSPECTOR_DA().prd_lista_inspectores(CRITERIO);
        }
        public T_GENM_INSPECTOR prd_sel_insp_per_natu(int ID_PERSONA_NATURAL)
        {
            return new T_GENM_INSPECTOR_DA().prd_sel_insp_per_natu(ID_PERSONA_NATURAL);
        }
        public List<T_GENM_INSPECTOR> prd_select_inspectores()
        {
            return new T_GENM_INSPECTOR_DA().prd_select_inspectores();
        }
        public List<T_GENM_INSPECTOR> prd_sel_inspectores_ds(string XTIPOINSPECTOR)
        {
            return new T_GENM_INSPECTOR_DA().prd_sel_inspectores_ds(XTIPOINSPECTOR);
        }
        public List<T_GENM_INSPECTOR> prd_lista_instor_responsables(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_INSPECTOR_DA().prd_lista_instor_responsables(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA);
        }
        public List<T_GENM_INSPECTOR> prd_sel_inspector_cordtec_ds(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_INSPECTOR_DA().prd_sel_inspector_cordtec_ds(In_Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_INSPECTOR> prd_sel_det_inspectores(string XINSPECTOR)
        {
            return new T_GENM_INSPECTOR_DA().prd_sel_det_inspectores(XINSPECTOR);
        }
        public List<T_GENM_INSPECTOR> prd_lista_instor_respons_avsec(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA, string XIdCiudad, int IdGiro, int IdHabilitacion)
        {
            return new T_GENM_INSPECTOR_DA().prd_lista_instor_respons_avsec(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, XIdCiudad, IdGiro, IdHabilitacion);
        }
        public List<T_GENM_INSPECTOR> prd_list_insp_resp_air_ope(int ID_PERSONA_JURIDICA, string XID_ANO, int ID_MES, string XID_COORDINACION_TECNICA, int ID_GIRO , int ID_HABILITACION = 0)
        {
            return new T_GENM_INSPECTOR_DA().prd_list_insp_resp_air_ope(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);
        }
        public List<T_GENM_INSPECTOR> prd_lista_instor_avsec_reg(int ID_PERSONA_JURIDICA, string XID_ANO, string XID_COORDINACION_TECNICA, string XIdCiudad, int IdGiro, int IdHabilitacion)
        {
            return new T_GENM_INSPECTOR_DA().prd_lista_instor_avsec_reg(ID_PERSONA_JURIDICA, XID_ANO, XID_COORDINACION_TECNICA, XIdCiudad, IdGiro, IdHabilitacion);
        }
        public List<T_GENM_INSPECTOR> prd_list_insp_avsec_prog( string XID_COORDINACION_TECNICA)
        {
            return new T_GENM_INSPECTOR_DA().prd_list_insp_avsec_prog(XID_COORDINACION_TECNICA);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_actividad(string Id_Plan_Vigilancia, string In_Mes)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_actividad(Id_Plan_Vigilancia, In_Mes);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_avsec_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_avsec_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Giro, Id_Habilitacion);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_nav_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_aerodro_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_aerodro_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Aerodromo);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_air_ope_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_air_ope_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);
        }
        public List<T_GENM_INSPECTOR> prd_sel_pag_Inspector(string NombresInspector, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_INSPECTOR_DA().prd_sel_pag_Inspector(NombresInspector, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_create_inspector(T_GENM_INSPECTOR o_Inspector)
        {
            return new T_GENM_INSPECTOR_DA().prd_create_inspector(o_Inspector);
        }
        public T_GENM_INSPECTOR prd_det_inspector(T_GENM_INSPECTOR o_TGENM_INSPECTOR)
        {
            return new T_GENM_INSPECTOR_DA().prd_det_inspector(o_TGENM_INSPECTOR);
        }
        public Dictionary<string, object> prd_actualiza_inspector(T_GENM_INSPECTOR o_Inspector)
        {
            return new T_GENM_INSPECTOR_DA().prd_actualiza_inspector(o_Inspector);
        }
        public List<T_GENM_INSPECTOR> prd_combo_inspector()
        {
            return new T_GENM_INSPECTOR_DA().prd_combo_inspector();
        }
        public List<T_GENM_INSPECTOR> prd_get_insp_air_ope_pv_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_insp_air_ope_pv_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Plan_Vigilancia_DS);
        }
        public List<T_GENM_INSPECTOR> prd_get_air_ope_tinsp_planif(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Estado_Plan_Vigilancia_DS, string Id_Tipo_Inspeccion)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_air_ope_tinsp_planif(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Plan_Vigilancia_DS, Id_Tipo_Inspeccion);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);
        }
        public List<T_GENM_INSPECTOR> prd_list_correo_suspension(int In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_INSPECTOR_DA().prd_list_correo_suspension(In_Id_Coordinacion_Tecnica);
        }
        public List<T_GENM_INSPECTOR> prd_get_inspector_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Persona_Juridica, string Id_Aerodromo)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_inspector_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Persona_Juridica, Id_Aerodromo);
        }

        public List<T_GENM_INSPECTOR> prd_get_reg_insp_air_ope_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_reg_insp_air_ope_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica);
        }

        public List<T_GENM_INSPECTOR> prd_prog_insp_pj_ds(int Id_Persona_Juridica)
        {
            return new T_GENM_INSPECTOR_DA().prd_prog_insp_pj_ds(Id_Persona_Juridica);
        }
        public List<T_GENM_INSPECTOR> prd_firma_oficio_ps(int Id_Coordinacion_Tecnica, int Id_Cargo)
        {
            return new T_GENM_INSPECTOR_DA().prd_firma_oficio_ps(Id_Coordinacion_Tecnica, Id_Cargo);
        }
        public List<T_GENM_INSPECTOR> prd_get_insp_x_tipo_inspector(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica, int Id_Tipo_Inspector)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_insp_x_tipo_inspector(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion, Id_Persona_Juridica, Id_Tipo_Inspector);
        }
        public List<T_GENM_INSPECTOR> prd_get_ct_inspector(int Id_CT)
        {
            return new T_GENM_INSPECTOR_DA().prd_get_ct_inspector(Id_CT);
        }
    }
}
