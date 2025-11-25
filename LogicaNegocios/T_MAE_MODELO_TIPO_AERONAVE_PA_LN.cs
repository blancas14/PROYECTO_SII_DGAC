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
    public class T_MAE_MODELO_TIPO_AERONAVE_PA_LN
    {
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_pagina_mod_tip_aer_pa(string Filtro_Descripcion, string Filtro_Tipo_Aeronave, int NumPag, int CantRegxPag)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_pagina_mod_tip_aer_pa(Filtro_Descripcion, Filtro_Tipo_Aeronave, NumPag, CantRegxPag);
        }
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_pagina_new_mod_tip_aer_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, string Filtro_Fabricante, int NumPag, int CantRegxPag)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_pagina_new_mod_tip_aer_pa(Filtro_Descripcion, Filtro_Tipo_Modelo, Filtro_Fabricante, NumPag, CantRegxPag);
        }
        public T_MAE_MODELO_TIPO_AERONAVE_PA prd_detalle_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_detalle_mod_tip_aer_pa(o_TMAE_MODELOTIPOAERONAVEPA);
        }
        public Dictionary<string, object> prd_inserta_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_inserta_mod_tip_aer_pa(o_TMAE_MODELOTIPOAERONAVEPA);
        }
        public Dictionary<string, object> prd_actualiza_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_actualiza_mod_tip_aer_pa(o_TMAE_MODELOTIPOAERONAVEPA);
        }
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_sel_modelo_tip_aeroanve()
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_sel_modelo_tip_aeroanve();
        }
        public List<string> prd_sel_tp_aero_mod_tip_mod_pa(string Id_Tipo_Aero_Modelo)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_sel_tp_aero_mod_tip_mod_pa(Id_Tipo_Aero_Modelo);
        }

        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> prd_Pag_ModeloTipoAeronavePA(string Filtro_Descripcion, string objTipoAeronave, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_Pag_ModeloTipoAeronavePA(Filtro_Descripcion, objTipoAeronave, Filtro_Fabricante, NumPag, CantRegxPag);
        }

        public List<BEAutocomplete> prd_BuscaTipomodeloAeronavePA(string Filtro, string _t_aeronave, string _fabricante)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_BuscaTipomodeloAeronavePA(Filtro, _t_aeronave, _fabricante);
        }
        public T_MAE_MODELO_TIPO_AERONAVE_PA prd_det_mod_tip_aer_pa(T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().prd_det_mod_tip_aer_pa(o_TMAE_MODELOTIPOAERONAVEPA);
        }
        public List<T_MAE_MODELO_TIPO_AERONAVE_PA> Prd_Obtener_Info_Tipo_Aeronave(string Usuario_SIIDGAC, string idioma)
        {
            return new T_MAE_MODELO_TIPO_AERONAVE_PA_DA().Prd_Obtener_Info_Tipo_Aeronave(Usuario_SIIDGAC, idioma);
        }
    }  
}
