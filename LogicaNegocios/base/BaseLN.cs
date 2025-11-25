using AccesoDatos.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios.Base
{
    public class BaseLN
    {
        public string EjecutarConsulta(string consulta)
        {
            return new BaseConexion().EjecutarConsulta(consulta);
        }
    }
}
