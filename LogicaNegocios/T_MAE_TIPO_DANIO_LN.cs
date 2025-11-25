using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LogicaNegocios
{
    public class T_MAE_TIPO_DANIO_LN
    {
        public List<T_MAE_TIPO_DANIO> prd_lista_TIpoDanio()
        {
            return new T_MAE_TIPO_DANIO_DA().prd_lista_TIpoDanio();
        }
    }
}
