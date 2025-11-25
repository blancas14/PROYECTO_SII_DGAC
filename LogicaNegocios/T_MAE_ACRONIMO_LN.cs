using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ACRONIMO_LN
    {
        public List<T_MAE_ACRONIMO> prd_select_acronimo()
        {
            return new T_MAE_ACRONIMO_DA().prd_select_acronimo();
        }


    }
}
