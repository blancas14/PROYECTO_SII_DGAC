using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MANUAL_DGAC_LN
    {        
        public List<T_GENM_MANUAL_DGAC> prd_listar_manual()
        {
            return new T_GENM_MANUAL_DGAC_DA().prd_listar_manual();
        }
        public T_GENM_MANUAL_DGAC prd_get_manual(string Index)
        {
            return new T_GENM_MANUAL_DGAC_DA().prd_get_manual(Index);
        }
    }
}
