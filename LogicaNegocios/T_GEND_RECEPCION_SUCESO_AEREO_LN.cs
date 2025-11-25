using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_RECEPCION_SUCESO_AEREO_LN
    {
        public List<T_GEND_RECEPCION_SUCESO_AEREO> prd_sel_recepcion_suceso_aereo(string XID_SUCESO_AEREO)
        {
            return new T_GEND_RECEPCION_SUCESO_AEREO_DA().prd_sel_recepcion_suceso_aereo(XID_SUCESO_AEREO);
        }
    }
}
