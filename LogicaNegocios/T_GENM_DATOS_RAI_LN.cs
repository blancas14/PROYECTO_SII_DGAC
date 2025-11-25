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
    public class T_GENM_DATOS_RAI_LN
    {
        public T_GENM_DATOS_RAI prd_get_datos_rai(int Id_Reporte_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_get_datos_rai(Id_Reporte_Rai);
        }
        public Dictionary<string, object> prd_insertar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico, XElement xEleDatosRap)
        {
            return new T_GENM_DATOS_RAI_DA().prd_insertar_rai(o_Rai, xEleNotificador, xEleDatosBasico, xEleDatosRap);
        }
        public Dictionary<string, object> prd_update_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_DATOS_RAI_DA().prd_update_rai(o_Rai, xEleNotificador, xEleDatosBasico);
        }

        public List<T_GENM_DATOS_RAI> prd_sel_pag_bandeja_rai(int Id_Usuario, int Id_Ct, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_DATOS_RAI_DA().prd_sel_pag_bandeja_rai(Id_Usuario, Id_Ct, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public bool prd_actualiza_recepcion(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_actualiza_recepcion(o_Rai);
        }
        public Dictionary<string, object> prd_baja_rai(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_baja_rai(o_Rai);
        }
        public Dictionary<string, object> prd_save_procesar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_DATOS_RAI_DA().prd_save_procesar_rai(o_Rai, xEleNotificador, xEleDatosBasico);
        }
        public Dictionary<string, object> prd_save_desaprobar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_DATOS_RAI_DA().prd_save_desaprobar_rai(o_Rai, xEleNotificador, xEleDatosBasico);
        }
        public Dictionary<string, object> prd_save_habilitar_rai(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_save_habilitar_rai(o_Rai);
        }
        public T_GENM_DATOS_RAI prd_rpt_rai(string str_fec_ini, string str_fec_fin, string Id_Area, string Id_Situacion, string Id_Estado)
        {
            return new T_GENM_DATOS_RAI_DA().prd_rpt_rai(str_fec_ini, str_fec_fin, Id_Area, Id_Situacion, Id_Estado);
        }
        public T_GENM_DATOS_RAI prd_view_datos_rai(int Id_Reporte_Rai, int Id_Identificador)
        {
            return new T_GENM_DATOS_RAI_DA().prd_view_datos_rai(Id_Reporte_Rai, Id_Identificador);
        }
        public T_GENM_DATOS_RAI prd_get_filtro_rai()
        {
            return new T_GENM_DATOS_RAI_DA().prd_get_filtro_rai();
        }
        public Dictionary<string, object> prd_update_rai_adrep(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_update_rai_adrep(o_Rai);
        }
        public Dictionary<string, object> prd_gestionar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_DATOS_RAI_DA().prd_gestionar_rai(o_Rai, xEleNotificador, xEleDatosBasico);
        }
        public Dictionary<string, object> prd_actualiza_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico)
        {
            return new T_GENM_DATOS_RAI_DA().prd_actualiza_rai(o_Rai, xEleNotificador, xEleDatosBasico);
        }
        public List<T_GENM_DATOS_RAI> prd_sel_pag_band_rai(int Id_Usuario, int Id_Ct, string str_fec_ini, string str_fec_fin, int page = 1, int pageSize = 10)
        {
            return new T_GENM_DATOS_RAI_DA().prd_sel_pag_band_rai(Id_Usuario, Id_Ct, str_fec_ini, str_fec_fin, page, pageSize);
        }
        public bool prd_update_recepcion(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_update_recepcion(o_Rai);
        }
        public Dictionary<string, object> prd_save_trasladar_rai(T_GENM_DATOS_RAI o_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_save_trasladar_rai(o_Rai);
        }
        public Dictionary<string, object> prd_finalizar_rai(T_GENM_DATOS_RAI o_Rai, XElement xEleNotificador, XElement xEleDatosBasico, XElement xEleDatosRap)
        {
            return new T_GENM_DATOS_RAI_DA().prd_finalizar_rai(o_Rai, xEleNotificador, xEleDatosBasico, xEleDatosRap);
        }
        public string prd_correo_trasladar_rai(int Id_Reporte_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_correo_trasladar_rai(Id_Reporte_Rai);
        }
        public string prd_correo_finaliza_rai(int Id_Reporte_Rai)
        {
            return new T_GENM_DATOS_RAI_DA().prd_correo_finaliza_rai(Id_Reporte_Rai);
        }
    }
}
