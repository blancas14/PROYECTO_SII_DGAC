using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_CONTENIDO_PS_LN
    {
        public List<T_MAE_TIPO_CONTENIDO_PS> prd_lista_tipo_contenido()
        {
            return new T_MAE_TIPO_CONTENIDO_PS_DA().prd_lista_tipo_contenido();
        }
    }
}
