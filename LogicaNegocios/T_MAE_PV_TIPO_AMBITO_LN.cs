using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PV_TIPO_AMBITO_LN
    {
        public List<T_MAE_PV_TIPO_AMBITO> Prd_Lista_Tipo_Ambito(string DESCRIPCION)
        {
            return new T_MAE_PV_TIPO_AMBITO_DA().Prd_Lista_Tipo_Ambito(DESCRIPCION);
        }
    }
}
