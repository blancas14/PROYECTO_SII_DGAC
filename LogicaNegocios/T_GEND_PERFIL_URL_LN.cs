using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PERFIL_URL_LN
    {
        public List<T_GEND_PERFIL_URL> prd_sel_pag_perfil_url(string objPerfil, int NumPag, int CantRegxPag)
        {
            return new T_GEND_PERFIL_URL_DA().prd_pagina_perfil_url(objPerfil, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_inserta_perfil_url(T_GEND_PERFIL_URL objModelo)
        {
            return new T_GEND_PERFIL_URL_DA().prd_inserta_perfil_url(objModelo);
        }

        public Dictionary<string, object> prd_Eliminar_Perfil_Url(T_GEND_PERFIL_URL objModelo)
        {
            return new T_GEND_PERFIL_URL_DA().prd_Eliminar_Perfil_Url(objModelo);
        }
    }
}
