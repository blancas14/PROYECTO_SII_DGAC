using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_LICENCIA_LN
    {
        public List<T_MAE_TIPO_LICENCIA> prd_sel_pag_tipo_licencia(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_sel_pag_tipo_licencia(descripcion_esp, descripcion_ing, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_Tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_inserta_Tipo_Licencia(o_TMAE_TIPO_LICENCIA);
        }
        public T_MAE_TIPO_LICENCIA prd_det_tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_det_tipo_Licencia(o_TMAE_TIPO_LICENCIA);
        }
        public string prd_select_gend_tip_lic_eva(string Id_licencia)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_select_gend_tip_lic_eva(Id_licencia);
        }
        public string prd_select_gend_tip_lic_hab(string Id_licencia)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_select_gend_tip_lic_hab(Id_licencia);
        }
        public Dictionary<string, object> prd_actual_tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_actual_tipo_Licencia(o_TMAE_TIPO_LICENCIA);
        }
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_pag_tip_licen_habiltac(string Id_licencia, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_sel_pag_tip_licen_habiltac(Id_licencia, NumPag, CantRegxPag);
        }
        public string prd_select_gend_tip_lic_Rest(string Id_licencia)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_select_gend_tip_lic_Rest(Id_licencia);
        }
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_pag_tip_licen_Evaluac(string Id_licencia, int NumPag = 1, int CantRegxPag = 5)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_sel_pag_tip_licen_Evaluac(Id_licencia, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_RESTRICCION> prd_sel_pag_tip_licen_restriccion(string Id_licencia, int NumPag = 1, int CantRegxPag = 5)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_sel_pag_tip_licen_restriccion(Id_licencia, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_LICENCIA> prd_select_tipo_licencia()
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_select_tipo_licencia();
        }
        public List<T_MAE_TIPO_LICENCIA> Prd_Select_Tipo_Licencia_Prevalidacion()
        {
            return new T_MAE_TIPO_LICENCIA_DA().Prd_Select_Tipo_Licencia_Prevalidacion();
        }
        public List<T_MAE_TIPO_LICENCIA> prd_ListaTipoLicenciaTOnline(string objOption)
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_ListaTipoLicenciaTOnline(objOption);
        }
        public List<T_MAE_TIPO_LICENCIA> prd_get_tipo_licencia()
        {
            return new T_MAE_TIPO_LICENCIA_DA().prd_get_tipo_licencia();
        }
        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Lista_Tipo_Licencia()
        {
            return new T_MAE_TIPO_LICENCIA_DA().Prd_Obtener_Lista_Tipo_Licencia();
        }
        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Lista_Tipo_Licencia_WCF()
        {
            return new T_MAE_TIPO_LICENCIA_DA().Prd_Obtener_Lista_Tipo_Licencia_WCF();
        }
        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Info_Tipo_Licencia(string Usuario_SIIDGAC, string idioma)
        {
            return new T_MAE_TIPO_LICENCIA_DA().Prd_Obtener_Info_Tipo_Licencia(Usuario_SIIDGAC, idioma);
        }
    }
}
