using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TUPA_LN
    {
        public List<T_MAE_TUPA> PRD_SEL_PAG_TUPA(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TUPA_DA().PRD_SEL_PAG_TUPA(descripcion, NumPag, CantRegxPag);
        }

        public T_MAE_TUPA PRD_DET_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            return new T_MAE_TUPA_DA().PRD_DET_TUPA(o_MAE_TUPA);
        }

        public Dictionary<string, object> PR_INSERT_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            return new T_MAE_TUPA_DA().PR_INSERT_TUPA(o_MAE_TUPA);
        }

        public Dictionary<string, object> PRD_ACTUALIZA_TUPA(T_MAE_TUPA o_MAE_TUPA)
        {
            return new T_MAE_TUPA_DA().PRD_ACTUALIZA_TUPA(o_MAE_TUPA);
        }

        public List<T_MAE_TUPA> PRD_SEL_TUPA()
        {
            return new T_MAE_TUPA_DA().PRD_SEL_TUPA();
        }
    }
}
