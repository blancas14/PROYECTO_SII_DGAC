using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SISTEMA_PROPULSION_PA_LN
    {
        public List<T_MAE_SISTEMA_PROPULSION_PA> prd_ListaSistemaPropulsion(string descripcion)
        {
            return new T_MAE_SISTEMA_PROPULSION_PA_DA().prd_ListaSistemaPropulsion(descripcion);
        }
    }
}
