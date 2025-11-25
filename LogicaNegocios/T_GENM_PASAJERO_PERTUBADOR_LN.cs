using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PASAJERO_PERTUBADOR_LN
    {
        public List<T_GENM_PASAJERO_PERTUBADOR> prd_lista_pasajero(string Index)
        {
            return new T_GENM_PASAJERO_PERTUBADOR_DA().prd_lista_pasajero(Index);
        }
    }
}
