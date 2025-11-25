using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PV_ITEM_EVALUACION_LN
    {
        public List<T_MAE_PV_ITEM_EVALUACION> Prd_Select_Item_Evaluacion()
        {
            return new T_MAE_PV_ITEM_EVALUACION_DA().Prd_Select_Item_Evaluacion();
        }
    }
}
