using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_EVENTO_SUCESO_LN
    {
        public List<T_MAE_EVENTO_SUCESO> prd_listar_evento_suceso()
        {
            return new T_MAE_EVENTO_SUCESO_DA().prd_listar_evento_suceso();
        }
    }
}
