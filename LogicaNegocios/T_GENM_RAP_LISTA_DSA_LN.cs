using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RAP_LISTA_DSA_LN
    {
        public List<T_GENM_RAP_LISTA_DSA> prd_sel_rap_lista_dsa()
        {
            return new T_GENM_RAP_LISTA_DSA_DA().prd_sel_rap_lista_dsa();
        }
        public List<T_GENM_RAP_LISTA_DSA> prd_pag_lista_rap(string DESCRIPCION, int page = 1, int pageSize = 10)
        {
            return new T_GENM_RAP_LISTA_DSA_DA().prd_pag_lista_rap(DESCRIPCION, page, pageSize);
        }
        public T_GENM_RAP_LISTA_DSA prd_detalle_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            return new T_GENM_RAP_LISTA_DSA_DA().prd_detalle_rap_lista(o_Rap_Lista);
        }
        public Dictionary<string, object> prd_inserta_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            return new T_GENM_RAP_LISTA_DSA_DA().prd_inserta_rap_lista(o_Rap_Lista);
        }
        public Dictionary<string, object> prd_actualiza_rap_lista(T_GENM_RAP_LISTA_DSA o_Rap_Lista)
        {
            return new T_GENM_RAP_LISTA_DSA_DA().prd_actualiza_rap_lista(o_Rap_Lista);
        }
    }
}
