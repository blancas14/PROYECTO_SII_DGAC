using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FILE_OPERA_VUELO_DRP_LN
    {
        public Dictionary<string, object> PRD_INSERT_FILE_OPERA_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            return new T_GENM_FILE_OPERA_VUELO_DRP_DA().PRD_INSERT_FILE_OPERA_DRP(o_TGENM_FILE_OPERA_VUELO_DRP);
        }
        public Dictionary<string, object> PRD_REMOVE_FILE_OPERA_DRP(T_GENM_FILE_OPERA_VUELO_DRP o_TGENM_FILE_OPERA_VUELO_DRP)
        {
            return new T_GENM_FILE_OPERA_VUELO_DRP_DA().PRD_REMOVE_FILE_OPERA_DRP(o_TGENM_FILE_OPERA_VUELO_DRP);
        }
        public List<T_GENM_FILE_OPERA_VUELO_DRP> prd_select_Load_History()
        {
            return new T_GENM_FILE_OPERA_VUELO_DRP_DA().prd_select_Load_History();
        }
    }
}
