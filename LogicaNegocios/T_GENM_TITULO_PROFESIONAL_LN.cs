using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TITULO_PROFESIONAL_LN
    {
        public List<T_GENM_TITULO_PROFESIONAL> PRD_SEL_PAG_TITULO_PROFESIONAL(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TITULO_PROFESIONAL_DA().PRD_SEL_PAG_TITULO_PROFESIONAL(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_TITULO_PROFESIONAL PRD_DET_TIPO_MODALIDAD(T_GENM_TITULO_PROFESIONAL o_GENM_TITULO_PROFESIONAL)
        {
            return new T_GENM_TITULO_PROFESIONAL_DA().PRD_DET_TIPO_MODALIDAD(o_GENM_TITULO_PROFESIONAL);
        }
        public Dictionary<string, object> PRD_INSERT_TITULO_PROF(T_GENM_TITULO_PROFESIONAL o_TGENM_TITULO_PROFESIONAL)
        {
            return new T_GENM_TITULO_PROFESIONAL_DA().PRD_INSERT_TITULO_PROF(o_TGENM_TITULO_PROFESIONAL);
        }
        public Dictionary<string, object> PRD_UPDATE_TITULO_PROF(T_GENM_TITULO_PROFESIONAL o_TGENM_TITULO_PROFESIONAL)
        {
            return new T_GENM_TITULO_PROFESIONAL_DA().PRD_UPDATE_TITULO_PROF(o_TGENM_TITULO_PROFESIONAL);
        }
    }
}
