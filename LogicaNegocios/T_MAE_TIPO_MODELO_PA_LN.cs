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
    public class T_MAE_TIPO_MODELO_PA_LN
    {
        public List<T_MAE_TIPO_MODELO_PA> prd_pagina_tipo_modelo_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_pagina_tipo_modelo_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_MAE_TIPO_MODELO_PA> prd_select_tipo_modelo_pa()
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_select_tipo_modelo_pa();
        }
        public T_MAE_TIPO_MODELO_PA prd_detalle_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_detalle_tipo_modelo_pa(o_TMAE_TIPO_MODELO_PA);
        }
        public Dictionary<string, object> prd_inserta_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_inserta_tipo_modelo_pa(o_TMAE_TIPO_MODELO_PA);
        }
        public Dictionary<string, object> prd_actualiza_tipo_modelo_pa(T_MAE_TIPO_MODELO_PA o_TMAE_TIPO_MODELO_PA)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_actualiza_tipo_modelo_pa(o_TMAE_TIPO_MODELO_PA);
        }
        public List<T_MAE_TIPO_MODELO_PA> prd_sel_det_mod_tip_aer_pa(string XTIPOMODELOPA, string XFABRICANTE)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_sel_det_mod_tip_aer_pa(XTIPOMODELOPA, XFABRICANTE);
        }

        public List<BEAutocomplete> prd_BuscaTipomodelo(string Filtro, string _t_modelo, string _fabricante)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_BuscaTipomodelo(Filtro, _t_modelo, _fabricante);
        }
        public List<BEAutocomplete> prd_search_Tipomodelo(string Filtro, string _t_modelo, string _fabricante)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_search_Tipomodelo(Filtro, _t_modelo, _fabricante);
        }
        public List<T_MAE_TIPO_MODELO_PA> prd_sel_det_mod_tip_aer(string Index)
        {
            return new T_MAE_TIPO_MODELO_PA_DA().prd_sel_det_mod_tip_aer(Index);
        }
    }
}
