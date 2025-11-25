using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_RESULTADO_LISTA_DSA_LN
    {
        public List<T_MAE_RESULTADO_LISTA_DSA> prd_lista_resultado_dsa()
        {
            return new T_MAE_RESULTADO_LISTA_DSA_DA().prd_lista_resultado_dsa();
        }
    }
}
