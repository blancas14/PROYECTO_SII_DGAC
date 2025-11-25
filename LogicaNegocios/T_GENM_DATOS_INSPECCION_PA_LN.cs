using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_INSPECCION_PA_LN
    {
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspector(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_bandeja_inspector(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Inspeccion);
        }
        public T_GENM_DATOS_INSPECCION_PA prd_detalle_dat_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_detalle_dat_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
        }
        public Dictionary<string, object> prd_inserta_dato_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_inserta_dato_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
        }
        public Dictionary<string, object> prd_inserta_dato_obs_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_inserta_dato_obs_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
        }
       /* public Dictionary<string, object> prd_actualiza_dat_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_actualiza_dat_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
        }
         */
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_informacion_inspec()
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_informacion_inspec();
        }
        public Dictionary<string, object> prd_devolver_aeronave(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_devolver_aeronave(o_TGENM_DATOSINSPECCIONPA);
        }
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_dat_inspec_pa(string XCONTAREGISTRO)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_dat_inspec_pa(XCONTAREGISTRO);
        }
        public List<T_GENM_DATOS_INSPECCION_PA> prd_sel_dato_aeroanve(string XAERONAVEPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_sel_dato_aeroanve(XAERONAVEPA);
        }        
        /*public List<T_GENM_DATOS_INSPECCION_PA> prd_detalle_dat_inspec_pa(string XDATOSINSPECCION)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_detalle_dat_inspec_pa(XDATOSINSPECCION);
        }*/
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_devolver_aeronavepa(string XPERSONAJURIDICA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_devolver_aeronavepa(XPERSONAJURIDICA);
        }
        public List<T_GENM_DATOS_INSPECCION_PA> prd_sel_dato_aeronave(string XAERONAVEPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_sel_dato_aeronave(XAERONAVEPA);
        }
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspectores(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_bandeja_inspectores(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Inspeccion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_actualiza_certificado_aero(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_actualiza_certificado_aero(o_TGENM_DATOSINSPECCIONPA);
        }
        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_bandeja_inspec_padm(string txtRazonSocial, string txtMatricula, string txtSerie, string filtro_Tipo_Aeronave, string filtro_Tipo_Servicio, string filtro_Inspeccion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_bandeja_inspec_padm(txtRazonSocial, txtMatricula, txtSerie, filtro_Tipo_Aeronave, filtro_Tipo_Servicio, filtro_Inspeccion, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_update_dato_inspec_pa(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_update_dato_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
        }
        public Dictionary<string, object> prd_inserta_obs_inspec_padm(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_inserta_obs_inspec_padm(o_TGENM_DATOSINSPECCIONPA);
        }
        public Dictionary<string, object> prd_update_obs_inspec_padm(T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_update_obs_inspec_padm(o_TGENM_DATOSINSPECCIONPA);
        }

        public Dictionary<string, object> Prd_Delete_Inspeccion(T_GENM_DATOS_INSPECCION_PA o_T_GENM_DATOS_INSPECCION_PA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().Prd_Delete_Inspeccion(o_T_GENM_DATOS_INSPECCION_PA);
        }

        public T_GENM_AERONAVE_PA prd_Get_InfoHistorica_Aeronave(T_GENM_AERONAVE_PA o_GENM_AERONAVE_PA)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_Get_InfoHistorica_Aeronave(o_GENM_AERONAVE_PA);
        }

        public List<T_GENM_DATOS_INSPECCION_PA> prd_select_dat_inspec_pa2(string XCONTAREGISTRO,int page = 0, int pageSize = 10)
        {
            return new T_GENM_DATOS_INSPECCION_PA_DA().prd_select_dat_inspec_pa2(XCONTAREGISTRO, page, pageSize);
        }
    }
}
