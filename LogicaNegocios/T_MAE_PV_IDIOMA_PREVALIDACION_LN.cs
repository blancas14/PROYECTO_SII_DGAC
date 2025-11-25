using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_PV_IDIOMA_PREVALIDACION_LN
    {
        public List<T_MAE_PV_IDIOMA_PREVALIDACION> Prd_Select_Idioma_Prevalidacion_Pv()
        {
            return new T_MAE_PV_IDIOMA_PREVALIDACION_DA().Prd_Select_Idioma_Prevalidacion_Pv();
        }
    }
}
