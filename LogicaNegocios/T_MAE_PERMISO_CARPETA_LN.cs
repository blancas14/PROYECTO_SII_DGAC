using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_PERMISO_CARPETA_LN
    {
        public List<T_MAE_PERMISO_CARPETA> prd_lista_permiso_carpeta()
        {
            return new T_MAE_PERMISO_CARPETA_DA().prd_lista_permiso_carpeta();
        }
    }
}
