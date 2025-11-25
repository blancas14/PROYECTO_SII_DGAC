using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_MEDICO_LN
    {
        public List<T_MAE_TIPO_MEDICO> Prd_Select_Tipo_Medico()
        {
            return new T_MAE_TIPO_MEDICO_DA().Prd_Select_Tipo_Medico();
        }
    }
}
