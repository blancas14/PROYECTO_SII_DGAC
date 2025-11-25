using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIF_PERMISO_AUT_LN
    {
        public Dictionary<string, object> PRD_NOTIF_PERMISO_AUT(T_GENM_NOTIF_PERMISO_AUT o_T_GENM_NOTIF_PERMISO_AUT)
        {
            return new T_GENM_NOTIF_PERMISO_AUT_DA().PRD_NOTIF_PERMISO_AUT(o_T_GENM_NOTIF_PERMISO_AUT);
        }
    }
}
