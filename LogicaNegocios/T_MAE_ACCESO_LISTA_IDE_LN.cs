using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ACCESO_LISTA_IDE_LN
    {
        public List<T_MAE_ACCESO_LISTA_IDE> prd_get_acceso_ide()
        {
            return new T_MAE_ACCESO_LISTA_IDE_DA().prd_get_acceso_ide();
        }
    }
}
