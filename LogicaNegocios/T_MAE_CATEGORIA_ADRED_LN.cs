using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CATEGORIA_ADRED_LN
    {
        public List<T_MAE_CATEGORIA_ADRED> prd_listar_categoria_adrep()
        {
            return new T_MAE_CATEGORIA_ADRED_DA().prd_listar_categoria_adrep();
        }
    }
}
