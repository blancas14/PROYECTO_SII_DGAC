using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ACCESO_WWSS_SERVICE_LN
    {
        public List<T_GEND_ACCESO_WWSS_SERVICE> PRD_MSELECT_ACCESOS(int ID_USUARIO)
        {
            return new T_GEND_ACCESO_WWSS_SERVICE_DA().PRD_MSELECT_ACCESOS(ID_USUARIO);
        }
    }
}
