using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PARENTESCO_LN
    {
        public List<T_MAE_TIPO_PARENTESCO> PRD_PAGINA_TIPO_PARENTESCO(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_PARENTESCO_DA().PRD_PAGINA_TIPO_PARENTESCO(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_PARENTESCO PRD_DET_TIPO_PARENTESCO(T_MAE_TIPO_PARENTESCO o_MAE_TIPO_PARENTESCO)
        {
            return new T_MAE_TIPO_PARENTESCO_DA().PRD_DET_TIPO_PARENTESCO(o_MAE_TIPO_PARENTESCO);
        }
        public Dictionary<string, object> PRD_INSERT_TIPO_PARENTESCO(T_MAE_TIPO_PARENTESCO o_TMAE_TIPO_PARENTESCO)
        {
            return new T_MAE_TIPO_PARENTESCO_DA().PRD_INSERT_TIPO_PARENTESCO(o_TMAE_TIPO_PARENTESCO);
        }
        public Dictionary<string, object> PRD_UPDATE_TIPO_PARENTESCO(T_MAE_TIPO_PARENTESCO o_TMAE_TIPO_PARENTESCO)
        {
            return new T_MAE_TIPO_PARENTESCO_DA().PRD_UPDATE_TIPO_PARENTESCO(o_TMAE_TIPO_PARENTESCO);
        }
    }
}
