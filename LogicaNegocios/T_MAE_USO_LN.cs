using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_USO_LN
    {
        public List<T_MAE_USO> prd_select_uso()
        {
            return new T_MAE_USO_DA().prd_select_uso();
        }
    }
}
