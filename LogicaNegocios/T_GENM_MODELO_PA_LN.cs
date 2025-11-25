using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MODELO_PA_LN
    {
        public List<T_GENM_MODELO_PA> prd_pagina_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, int NumPag, int CantRegxPag)
        {
            return new T_GENM_MODELO_PA_DA().prd_pagina_modelo_pa(Filtro_Descripcion, Filtro_Tipo_Modelo, NumPag, CantRegxPag);
        }
        public List<T_GENM_MODELO_PA> prd_pagina_new_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_MODELO_PA_DA().prd_pagina_new_modelo_pa(Filtro_Descripcion, Filtro_Tipo_Modelo, Filtro_Fabricante, NumPag, CantRegxPag);
        }
        public List<T_GENM_MODELO_PA> prd_select_modelo_pa(int ID_TIPO_MODELO_PA)
        {
            return new T_GENM_MODELO_PA_DA().prd_select_modelo_pa(ID_TIPO_MODELO_PA);
        }
        public List<T_GENM_MODELO_PA> prd_select_modelo_all_pa()
        {
            return new T_GENM_MODELO_PA_DA().prd_select_modelo_all_pa();
        }
        public T_GENM_MODELO_PA prd_detalle_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            return new T_GENM_MODELO_PA_DA().prd_detalle_modelo_pa(o_TGENM_MODELOPA);
        }
        public Dictionary<string, object> prd_inserta_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            return new T_GENM_MODELO_PA_DA().prd_inserta_modelo_pa(o_TGENM_MODELOPA);
        }
        public Dictionary<string, object> prd_actualiza_modelo_pa(T_GENM_MODELO_PA o_TGENM_MODELOPA)
        {
            return new T_GENM_MODELO_PA_DA().prd_actualiza_modelo_pa(o_TGENM_MODELOPA);
        }
        public List<T_GENM_MODELO_PA> prd_pag_modelo_pa(string Filtro_Descripcion, string Filtro_Tipo_Modelo, string Filtro_Fabricante, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_MODELO_PA_DA().prd_pag_modelo_pa(Filtro_Descripcion, Filtro_Tipo_Modelo, Filtro_Fabricante, NumPag, CantRegxPag);
        }        
    }
}
