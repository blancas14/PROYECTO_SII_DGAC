using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PAIS_LN
    {
        public List<T_GENM_PAIS> prd_select_pais()
        {
            return new T_GENM_PAIS_DA().prd_select_pais();
        }
        public List<T_GENM_PAIS> Prd_Obtener_Lista_Pais_WCF()
        {
            return new T_GENM_PAIS_DA().Prd_Obtener_Lista_Pais_WCF();
        }
        public List<T_GENM_PAIS> prd_select_pais_Sin_Peru()
        {
            return new T_GENM_PAIS_DA().prd_select_pais_Sin_Peru();
        }
        public List<T_GENM_PAIS> prd_select_difer_pais_pe()
        {
            return new T_GENM_PAIS_DA().prd_select_difer_pais_pe();
        }

        public List<T_GENM_PAIS> prd_pagina_pais(string DESCRIPCION)
        {
            return new T_GENM_PAIS_DA().prd_pagina_pais(DESCRIPCION);
        }

        public T_GENM_PAIS prd_get_pais(int ID_PAIS)
        {
            return new T_GENM_PAIS_DA().prd_get_pais(ID_PAIS);
        }

        public Dictionary<string, object> prd_create_pais(T_GENM_PAIS o_Pais)
        {
            return new T_GENM_PAIS_DA().prd_create_pais(o_Pais);
        }

        public Dictionary<string, object> prd_update_pais(T_GENM_PAIS o_Pais)
        {
            return new T_GENM_PAIS_DA().prd_update_pais(o_Pais);
        }
    }
}
