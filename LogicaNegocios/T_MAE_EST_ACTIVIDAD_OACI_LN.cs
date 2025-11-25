using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_EST_ACTIVIDAD_OACI_LN
    {
        public List<T_MAE_EST_ACTIVIDAD_OACI> prd_lista_estado()
        {
            return new T_MAE_EST_ACTIVIDAD_OACI_DA().prd_lista_estado();
        }

        public List<T_MAE_EST_ACTIVIDAD_OACI> prd_Select_Est_Actividad_Oaci()
        {
            return new T_MAE_EST_ACTIVIDAD_OACI_DA().prd_Select_Est_Actividad_Oaci();
        }
    }
}
