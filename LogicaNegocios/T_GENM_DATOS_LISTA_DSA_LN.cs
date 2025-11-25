using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DATOS_LISTA_DSA_LN
    {
        public List<T_GENM_DATOS_LISTA_DSA> prd_select_datos_lista()
        {
            return new T_GENM_DATOS_LISTA_DSA_DA().prd_select_datos_lista();
        }
    }
}
