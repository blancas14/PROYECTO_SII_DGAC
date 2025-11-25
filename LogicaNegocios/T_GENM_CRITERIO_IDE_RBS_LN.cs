using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CRITERIO_IDE_RBS_LN
    {
        public T_GENM_CRITERIO_IDE_RBS prd_get_datos_ide(string Id_Vigilancia_RBS)
        {
            return new T_GENM_CRITERIO_IDE_RBS_DA().prd_get_datos_ide(Id_Vigilancia_RBS);
        }
    }
}
