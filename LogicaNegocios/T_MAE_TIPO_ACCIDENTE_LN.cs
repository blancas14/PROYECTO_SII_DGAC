using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ACCIDENTE_LN
    {
        public List<T_MAE_TIPO_ACCIDENTE> prd_lista_TipoAccidente()
        {
            return new T_MAE_TIPO_ACCIDENTE_DA().prd_lista_TipoAccidente();
        }
    }
}
