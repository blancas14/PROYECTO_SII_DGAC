using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DISTRITO_LN
    {
        public List<T_GENM_DISTRITO> prd_select_distrito(string id_provincia)
        {
            return new T_GENM_DISTRITO_DA().prd_select_distrito(id_provincia);
        }
    }
}
