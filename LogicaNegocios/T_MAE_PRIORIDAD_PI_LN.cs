using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PRIORIDAD_PI_LN
    {
        public List<T_MAE_PRIORIDAD_PI> prd_select_prioridad_pi()
        {
            return new T_MAE_PRIORIDAD_PI_DA().prd_select_prioridad_pi();
        }
        public List<T_MAE_PRIORIDAD_PI> prd_pagina_prioridad_pi(T_MAE_PRIORIDAD_PI sPrioridadPI)
        {
            return new T_MAE_PRIORIDAD_PI_DA().prd_pagina_prioridad_pi(sPrioridadPI);
        }
        public T_MAE_PRIORIDAD_PI prd_obtener_prioridad_pi(int ID_PRIORIDAD_PI)
        {
            return new T_MAE_PRIORIDAD_PI_DA().prd_obtener_prioridad_pi(ID_PRIORIDAD_PI);
        }
        public Dictionary<string, object> prd_inserta_prioridad_pi(T_MAE_PRIORIDAD_PI oMaePrioridad)
        {
            return new T_MAE_PRIORIDAD_PI_DA().prd_inserta_prioridad_pi(oMaePrioridad);
        }
        public Dictionary<string, object> prd_modificar_prioridad_pi(T_MAE_PRIORIDAD_PI oMaePrioridad)
        {
            return new T_MAE_PRIORIDAD_PI_DA().prd_modificar_prioridad_pi(oMaePrioridad);
        }
    }
}
