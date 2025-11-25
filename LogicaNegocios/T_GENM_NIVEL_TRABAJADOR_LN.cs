using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NIVEL_TRABAJADOR_LN
    {
        public List<T_GENM_NIVEL_TRABAJADOR> PRD_PAG_TIPO_NIVEL_TRABAJADOR(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_NIVEL_TRABAJADOR_DA().PRD_PAG_TIPO_NIVEL_TRABAJADOR(descripcion, NumPag, CantRegxPag);
        }
        public T_GENM_NIVEL_TRABAJADOR PRD_DET_NIVEL_TRABAJADOR(T_GENM_NIVEL_TRABAJADOR o_GENM_NIVEL_TRABAJADOR)
        {
            return new T_GENM_NIVEL_TRABAJADOR_DA().PRD_DET_NIVEL_TRABAJADOR(o_GENM_NIVEL_TRABAJADOR);
        }
        public Dictionary<string, object> PRD_INSERT_NIVEL_TRABAJADOR(T_GENM_NIVEL_TRABAJADOR o_TGENM_NIVEL_TRABAJADOR)
        {
            return new T_GENM_NIVEL_TRABAJADOR_DA().PRD_INSERT_NIVEL_TRABAJADOR(o_TGENM_NIVEL_TRABAJADOR);
        }
        public Dictionary<string, object> PRD_UPDATE_NIVEL_TRABAJADOR(T_GENM_NIVEL_TRABAJADOR o_TGENM_NIVEL_TRABAJADOR)
        {
            return new T_GENM_NIVEL_TRABAJADOR_DA().PRD_UPDATE_NIVEL_TRABAJADOR(o_TGENM_NIVEL_TRABAJADOR);
        }
    }
}
