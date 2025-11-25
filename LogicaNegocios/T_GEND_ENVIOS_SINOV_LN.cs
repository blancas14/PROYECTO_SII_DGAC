using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ENVIOS_SINOV_LN
    {
        public List<T_GEND_ENVIOS_SINOV> prd_select_bandeja_sinov(string Index, int Id_CT)
        {
            return new T_GEND_ENVIOS_SINOV_DA().prd_select_bandeja_sinov(Index, Id_CT);
        }
    }
}
