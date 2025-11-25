using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_DEPENDENCIA_ATS_LN
    {
        public List<T_MAE_DEPENDENCIA_ATS> prd_lista_dependencia()
        {
            return new T_MAE_DEPENDENCIA_ATS_DA().prd_lista_dependencia();
        }
    }
}
