using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ACTIVIDAD_OACI_LN
    {
        public List<T_GEND_ACTIVIDAD_OACI> prd_lista_actividad(string Index)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_lista_actividad(Index);
        }
        public T_GEND_ACTIVIDAD_OACI prd_get_actividad_oaci(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_get_actividad_oaci(Actividad);
        }
        public Dictionary<string, object> prd_update_actividad(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_update_actividad(Actividad);
        }
        public Dictionary<string, object> prd_insert_actividad(T_GEND_ACTIVIDAD_OACI Actividad)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_insert_actividad(Actividad);
        }
        public List<T_GEND_ACTIVIDAD_OACI> prd_pagina_actividad(string Id_Informe_Oaci, int NumPag = 1, int CantRegxPag = 5)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_pagina_actividad(Id_Informe_Oaci, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_delete_actividad(T_GEND_ACTIVIDAD_OACI o_Actividad)
        {
            return new T_GEND_ACTIVIDAD_OACI_DA().prd_delete_actividad(o_Actividad);
        }
        
    }
}
