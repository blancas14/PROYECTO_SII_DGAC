using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CARGO_LN
    {
        public List<T_GENM_CARGO> prd_select_cargo()
        {
            return new T_GENM_CARGO_DA().prd_select_cargo();
        }
        public List<T_GENM_CARGO> prd_pagina_cargo(string DESCRIPCION)
        {
            return new T_GENM_CARGO_DA().prd_pagina_cargo(DESCRIPCION);
        }
        public T_GENM_CARGO prdget_cargo(int ID_CARGO)
        {
            return new T_GENM_CARGO_DA().prdget_cargo(ID_CARGO);
        }
        public Dictionary<string, object> prd_create_cargo(T_GENM_CARGO o_Cargo)
        {
            return new T_GENM_CARGO_DA().prd_create_cargo(o_Cargo);
        }
        public Dictionary<string, object> prd_update_cargo(T_GENM_CARGO o_Cargo)
        {
            return new T_GENM_CARGO_DA().prd_update_cargo(o_Cargo);
        }
        public List<T_GENM_CARGO> prd_cargo_oficio_ps(int Id_Cargo)
        {
            return new T_GENM_CARGO_DA().prd_cargo_oficio_ps(Id_Cargo);
        }
    }
}
