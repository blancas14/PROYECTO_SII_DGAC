using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_INSPECTOR_LN
    {
        public List<T_MAE_TIPO_INSPECTOR> prd_select_tipo_inspector(string Id_Coordinacion_Tecnica)
        {
            return new T_MAE_TIPO_INSPECTOR_DA().prd_select_tipo_inspector(Id_Coordinacion_Tecnica);
        }
    }
}
