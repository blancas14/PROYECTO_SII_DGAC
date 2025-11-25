using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARGO_OPERADOR_LN
    {
        public List<T_MAE_CARGO_OPERADOR> prd_select_cargo_operador()
        {
            return new T_MAE_CARGO_OPERADOR_DA().prd_select_cargo_operador();
        }
    }
}
