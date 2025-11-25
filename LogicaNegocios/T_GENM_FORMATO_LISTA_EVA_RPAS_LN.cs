using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FORMATO_LISTA_EVA_RPAS_LN
    {
        public List<T_GENM_FORMATO_LISTA_EVA_RPAS> PRD_PAG_FORMATO_LISTA_RPAS(string Codigo,string Ntc, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_FORMATO_LISTA_EVA_RPAS_DA().PRD_PAG_FORMATO_LISTA_RPAS(Codigo, Ntc, NumPag, CantRegxPag);
        }
        public T_GENM_FORMATO_LISTA_EVA_RPAS PRD_DET_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO_LISTA)
        {
            return new T_GENM_FORMATO_LISTA_EVA_RPAS_DA().PRD_DET_FORMATO_LISTA(o_GENM_FORMATO_LISTA);
        }
        public Dictionary<string, object> PRD_INSERT_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO_LISTA)
        {
            return new T_GENM_FORMATO_LISTA_EVA_RPAS_DA().PRD_INSERT_FORMATO_LISTA(o_GENM_FORMATO_LISTA);
        }
        public Dictionary<string, object> PRD_ACTUALIZA_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO_LISTA)
        {
            return new T_GENM_FORMATO_LISTA_EVA_RPAS_DA().PRD_ACTUALIZA_FORMATO_LISTA(o_GENM_FORMATO_LISTA);
        }
    }
}
