using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RECLAMO_SERVICIO_LN
    {
        public List<T_GENM_RECLAMO_SERVICIO> PRD_PAG_MENSAJES_SERVICIOS(int PAGE, int PAGESIZE, T_GENM_RECLAMO_SERVICIO o_GENM_RECLAMO_SERVICIO)
        {
            return new T_GENM_RECLAMO_SERVICIO_DA().PRD_PAG_MENSAJES_SERVICIOS(PAGE, PAGESIZE, o_GENM_RECLAMO_SERVICIO);
        }
    }
}
