using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_POSICION_HELICOPTERO_PA_LN
    {
        public List<T_GEND_POSICION_HELICOPTERO_PA> prd_pagina_posicion_helicoptero_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GEND_POSICION_HELICOPTERO_PA_DA().prd_pagina_posicion_helicoptero_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_GEND_POSICION_HELICOPTERO_PA> prd_select_pos_helico_pa()
        {
            return new T_GEND_POSICION_HELICOPTERO_PA_DA().prd_select_pos_helico_pa();
        }
        public T_GEND_POSICION_HELICOPTERO_PA prd_detalle_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            return new T_GEND_POSICION_HELICOPTERO_PA_DA().prd_detalle_posicion_helicoptero_pa(o_TGEND_POSICIONHELICOPTEROPA);
        }
        public Dictionary<string, object> prd_inserta_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            return new T_GEND_POSICION_HELICOPTERO_PA_DA().prd_inserta_posicion_helicoptero_pa(o_TGEND_POSICIONHELICOPTEROPA);
        }
        public Dictionary<string, object> prd_actualiza_posicion_helicoptero_pa(T_GEND_POSICION_HELICOPTERO_PA o_TGEND_POSICIONHELICOPTEROPA)
        {
            return new T_GEND_POSICION_HELICOPTERO_PA_DA().prd_actualiza_posicion_helicoptero_pa(o_TGEND_POSICIONHELICOPTEROPA);
        }
    }
}
