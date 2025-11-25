using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_GRUPO_TRAMITE_LICENCIA_LN
    {
        public List<T_MAE_GRUPO_TRAMITE_LICENCIA> prd_Select_Grupo_Tramite_Licencia()
        {
            return new T_MAE_GRUPO_TRAMITE_LICENCIA_DA().prd_Select_Grupo_Tramite_Licencia();
        }
    }
}
