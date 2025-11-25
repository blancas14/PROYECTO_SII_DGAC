using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REPLICA_VIGILANCIA_LN
    {
        public List<T_GENM_REPLICA_VIGILANCIA> prd_sel_pag_replica_pv(int objAnio, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_REPLICA_VIGILANCIA_DA().prd_sel_pag_replica_pv(objAnio, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_replica_pv(T_GENM_REPLICA_VIGILANCIA oReplica)
        {
            return new T_GENM_REPLICA_VIGILANCIA_DA().prd_inserta_replica_pv(oReplica);
        }
    }
}
