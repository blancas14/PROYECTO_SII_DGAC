using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_DIFICULTAD_OACI_LN
    {
        public List<T_MAE_DIFICULTAD_OACI> prd_get_dificultad_oaci()
        {
            return new T_MAE_DIFICULTAD_OACI_DA().prd_get_dificultad_oaci();
        }
    }
}
