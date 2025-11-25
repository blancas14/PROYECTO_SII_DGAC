using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PV_ESTADO_PREVALIDACION_LN
    {
        public List<T_MAE_PV_ESTADO_PREVALIDACION> Prd_Select_Estado_Prevalidacion_Derivacion_Pv()
        {
            return new T_MAE_PV_ESTADO_PREVALIDACION_DA().Prd_Select_Estado_Prevalidacion_Derivacion_Pv();
        }
    }
}
