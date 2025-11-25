using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PV_ESTADO_DERIVACION_LN
    {
        public List<T_MAE_PV_ESTADO_DERIVACION> Prd_Select_Estado_Derivacion()
        {
            return new T_MAE_PV_ESTADO_DERIVACION_DA().Prd_Select_Estado_Derivacion();
        }
    }
}
