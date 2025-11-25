using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MATERIA_AVSEC_LN
    {
        public List<T_MAE_MATERIA_AVSEC> prd_lista_materia()
        {
            return new T_MAE_MATERIA_AVSEC_DA().prd_lista_materia();
        }
    }
}
