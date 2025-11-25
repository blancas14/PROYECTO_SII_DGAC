using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_POSICION_TRENES_PA_LN
    {
        public List<T_GEND_POSICION_TRENES_PA> prd_pagina_pos_tren_pa(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GEND_POSICION_TRENES_PA_DA().prd_pagina_pos_tren_pa(Filtro, NumPag, CantRegxPag);
        }
        public List<T_GEND_POSICION_TRENES_PA> prd_select_posicion_tren_pa()
        {
            return new T_GEND_POSICION_TRENES_PA_DA().prd_select_posicion_tren_pa();
        }
        public T_GEND_POSICION_TRENES_PA prd_detalle_pos_tren_pa(T_GEND_POSICION_TRENES_PA o_TGEND_POSICIONTRENESPA)
        {
            return new T_GEND_POSICION_TRENES_PA_DA().prd_detalle_pos_tren_pa(o_TGEND_POSICIONTRENESPA);
        }
        public Dictionary<string, object> prd_inserta_pos_tren_pa(T_GEND_POSICION_TRENES_PA o_TGEND_POSICIONTRENESPA)
        {
            return new T_GEND_POSICION_TRENES_PA_DA().prd_inserta_pos_tren_pa(o_TGEND_POSICIONTRENESPA);
        }
        public Dictionary<string, object> prd_actualiza_pos_tren_pa(T_GEND_POSICION_TRENES_PA o_TGEND_POSICIONTRENESPA)
        {
            return new T_GEND_POSICION_TRENES_PA_DA().prd_actualiza_pos_tren_pa(o_TGEND_POSICIONTRENESPA);
        }
    }
}
