using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARGO_PI_LN
    {
        public List<T_MAE_CARGO_PI> prd_select_cargo_pi()
        {
            return new T_MAE_CARGO_PI_DA().prd_select_cargo_pi();
        }
        public List<T_MAE_CARGO_PI> prd_pagina_cargo_pi(T_MAE_CARGO_PI sCargoPI)
        {
            return new T_MAE_CARGO_PI_DA().prd_pagina_cargo_pi(sCargoPI);
        }
        public T_MAE_CARGO_PI prd_obtener_cargo_pi(int ID_CARGO)
        {
            return new T_MAE_CARGO_PI_DA().prd_obtener_cargo_pi(ID_CARGO);
        }
        public Dictionary<string, object> prd_inserta_cargo_pi(T_MAE_CARGO_PI oMaeCargo)
        {
            return new T_MAE_CARGO_PI_DA().prd_inserta_cargo_pi(oMaeCargo);
        }
        public Dictionary<string, object> prd_modificar_cargo_pi(T_MAE_CARGO_PI oMaeCargo)
        {
            return new T_MAE_CARGO_PI_DA().prd_modificar_cargo_pi(oMaeCargo);
        }
    }
}
