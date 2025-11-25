using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ANIO_SEMANA_RBS_LN
    {
        public T_MAE_ANIO_SEMANA_RBS prd_get_programacion_rbs(string Id_Vigilancia_RBS)
        {
            return new T_MAE_ANIO_SEMANA_RBS_DA().prd_get_programacion_rbs(Id_Vigilancia_RBS);
        }
    }
}
