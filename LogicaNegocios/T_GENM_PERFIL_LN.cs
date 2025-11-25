using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PERFIL_LN
    {
        public List<T_GENM_PERFIL> prd_pagina_perfil(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERFIL_DA().prd_pagina_perfil(Filtro, NumPag, CantRegxPag);
        }
        public T_GENM_PERFIL prd_detalle_perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_DA().prd_detalle_perfil(o_Genm_Perfil);
        }
        public Dictionary<string, object> prd_inserta_perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_DA().prd_inserta_perfil(o_Genm_Perfil);
        }
        public Dictionary<string, object> prd_actualiza_perfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_DA().prd_actualiza_perfil(o_Genm_Perfil);
        }
        public List<T_GENM_PERFIL> prd_lista_menu_perfil(string Perfil)
        {
            return new T_GENM_PERFIL_DA().prd_lista_menu_perfil(Perfil);
        }


        /*EXTRANET*/
        public List<T_GENM_PERFIL> prd_pagina_perfilE(string Filtro, string xid_persona_juridica, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERFIL_DA().prd_pagina_perfilE(Filtro, xid_persona_juridica, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_inserta_perfilE(T_GENM_PERFIL o_Genm_Perfil)
        {
            return new T_GENM_PERFIL_DA().prd_inserta_perfilE(o_Genm_Perfil);
        }

    }
}
