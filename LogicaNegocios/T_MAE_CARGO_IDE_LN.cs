using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARGO_IDE_LN
    {
        public List<T_MAE_CARGO_IDE> prd_select_cargo_ide()
        {
            return new T_MAE_CARGO_IDE_DA().prd_select_cargo_ide();
        }
    }
}
