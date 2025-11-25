using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_AULA_LN
    {
        public T_GENM_AULA prd_get_aula_instructor()
        {
            return new T_GENM_AULA_DA().prd_get_aula_instructor();
        }
        public List<T_GENM_AULA> prd_listar_aula()
        {
            return new T_GENM_AULA_DA().prd_listar_aula();
        }
    }
}
