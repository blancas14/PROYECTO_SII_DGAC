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
    public class T_GENM_FABRICANTE_PA_LN
    {
        public List<T_GENM_FABRICANTE_PA> prd_pagina_fabricante_pa(string objDescripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_pagina_fabricante_pa(objDescripcion, NumPag, CantRegxPag);
        }
        public List<T_GENM_FABRICANTE_PA> prd_select_fabricante_pa()
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_select_fabricante_pa();
        }
        public T_GENM_FABRICANTE_PA prd_detalle_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_detalle_fabricante_pa(o_TGENM_FABRICANTEPA);
        }
        public Dictionary<string, object> prd_inserta_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_inserta_fabricante_pa(o_TGENM_FABRICANTEPA);
        }
        public Dictionary<string, object> prd_actualiza_fabricante_pa(T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA)
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_actualiza_fabricante_pa(o_TGENM_FABRICANTEPA);
        }

        public List<BEAutocomplete> prd_BuscaFabricante(string Filtro)
        {
            return new T_GENM_FABRICANTE_PA_DA().prd_BuscaFabricante(Filtro);
        }

    }
}
