using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONSULTA_WWSS_SERVICE_LN
    {
        //APLICADO DESDE EL MÓDULO CONSULTAS PIDE
        public Dictionary<string, object> PRD_INSERT_CONSULTA_WWSS_SERVICE(T_GENM_CONSULTA_WWSS_SERVICE o_GENM_CONSULTA_WWSS_SERVICE)
        {
            return new T_GENM_CONSULTA_WWSS_SERVICE_DA().PRD_INSERT_CONSULTA_WWSS_SERVICE(o_GENM_CONSULTA_WWSS_SERVICE);
        }
        //APLICADO DESDE CUALQUIER MÓDULO DIFERENTE AL CONSULTAS PIDE
        public Dictionary<string, object> PRD_INSERT_CONSULTA_WWSS_ALL(T_GENM_CONSULTA_WWSS_SERVICE o_GENM_CONSULTA_WWSS_SERVICE)
        {
            return new T_GENM_CONSULTA_WWSS_SERVICE_DA().PRD_INSERT_CONSULTA_WWSS_ALL(o_GENM_CONSULTA_WWSS_SERVICE);
        }
    }
}
