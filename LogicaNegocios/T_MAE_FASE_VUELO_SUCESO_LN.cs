using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FASE_VUELO_SUCESO_LN
    {
        public List<T_MAE_FASE_VUELO_SUCESO> prd_select_fase_vuelo_suceso()
        {
            return new T_MAE_FASE_VUELO_SUCESO_DA().prd_select_fase_vuelo_suceso();
        }
    }
}
