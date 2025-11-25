using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROVINCIA_LN
    {
        public List<T_GENM_PROVINCIA> prd_select_provicnia(string id_departamento)
        {
            return new T_GENM_PROVINCIA_DA().prd_select_provicnia(id_departamento);
        }
    }
}
