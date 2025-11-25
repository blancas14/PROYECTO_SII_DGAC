using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_LISTA_ASOCIADA_DSA_LN
    {
        public List<T_GEND_LISTA_ASOCIADA_DSA> prd_lista_verificacion_dsa(int ID_CT)
        {
            return new T_GEND_LISTA_ASOCIADA_DSA_DA().prd_lista_verificacion_dsa(ID_CT);
        } 
    }
}
