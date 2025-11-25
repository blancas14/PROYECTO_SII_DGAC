using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DEPARTAMENTO_LN
    {
        public List<T_GENM_DEPARTAMENTO> prd_select_departamento()
        {
            return new T_GENM_DEPARTAMENTO_DA().prd_select_departamento();
        }
        public List<T_GENM_DEPARTAMENTO> prd_pagina_departamento(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GENM_DEPARTAMENTO_DA().prd_pagina_departamento(Filtro, NumPag, CantRegxPag);
        }
    }
}
