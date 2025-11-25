using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HELIPUERTO_LN
    {
        public List<T_GENM_HELIPUERTO> prd_sel_pag_helipuerto(string txtHelice, string txtPais, string txtDepartamento, string txtProvincia, string txt_Distrito, int NumPag = 1, int CantRegxPag = 10, string txtOaci = "", string txtIata = "")
        {
            return new T_GENM_HELIPUERTO_DA().prd_sel_pag_helipuerto(txtHelice, txtPais, txtDepartamento, txtProvincia, txt_Distrito, NumPag, CantRegxPag,txtOaci,txtIata);
        }
        public Dictionary<string, object> prd_inserta_helipuerto(T_GENM_HELIPUERTO o_TGEM_HELIPUERTO)
        {
            return new T_GENM_HELIPUERTO_DA().prd_inserta_helipuerto(o_TGEM_HELIPUERTO);
        }
        public Dictionary<string, object> prd_actualiza_helipuerto(T_GENM_HELIPUERTO o_TGEM_HELIPUERTO)
        {
            return new T_GENM_HELIPUERTO_DA().prd_actualiza_helipuerto(o_TGEM_HELIPUERTO);
        }        
        public T_GENM_HELIPUERTO prd_detalle_helipuerto(T_GENM_HELIPUERTO o_TGENM_HELIPUERTO)
        {
            return new T_GENM_HELIPUERTO_DA().prd_detalle_helipuerto(o_TGENM_HELIPUERTO);
        }
        public List<T_GENM_HELIPUERTO> prd_sel_cb_helipuerto()
        {
            return new T_GENM_HELIPUERTO_DA().prd_sel_cb_helipuerto();
        }
        /* Desarrollador: Cristhian Huangal
         * Fecha: 25/04/2016
         * Permite listar los registros de los Helipuertos(Capa Negocio)
         */
        public List<T_GENM_HELIPUERTO> prd_select_Helipuerto()
        {
            return new T_GENM_HELIPUERTO_DA().prd_select_Helipuerto();
        }
    }
}
