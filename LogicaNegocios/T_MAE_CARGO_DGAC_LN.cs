using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARGO_DGAC_LN
    {
        public List<T_MAE_CARGO_DGAC> PRD_PAG_CARGO_DGAC(T_MAE_CARGO_DGAC p_Mae_Cargo_DGAC, int NumPag, int CantRegxPag)
        {
            return new T_MAE_CARGO_DGAC_DA().PRD_PAG_CARGO_DGAC(p_Mae_Cargo_DGAC, NumPag, CantRegxPag);
        }

        public T_MAE_CARGO_DGAC PRD_DET_CARGO_DGAC(T_MAE_CARGO_DGAC o_MAE_CARGO_DGAC)
        {
            return new T_MAE_CARGO_DGAC_DA().PRD_DET_CARGO_DGAC(o_MAE_CARGO_DGAC);
        }

        public Dictionary<string, object> PRD_INSERT_CARGO_DGAC(T_MAE_CARGO_DGAC o_TMAE_CARGO_DGAC)
        {
            return new T_MAE_CARGO_DGAC_DA().PRD_INSERT_CARGO_DGAC(o_TMAE_CARGO_DGAC);
        }

        public Dictionary<string, object> PRD_UPDATE_CARGO_DGAC(T_MAE_CARGO_DGAC o_TMAE_CARGO_DGAC)
        {
            return new T_MAE_CARGO_DGAC_DA().PRD_UPDATE_CARGO_DGAC(o_TMAE_CARGO_DGAC);
        }

        public List<T_MAE_CARGO_DGAC> PRD_SEL_CARGO_DGAC()
        {
            return new T_MAE_CARGO_DGAC_DA().PRD_SEL_CARGO_DGAC();
        }
    }
}
