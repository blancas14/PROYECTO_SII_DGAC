using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REPOSITORIO_FILE_LN
    {
        public T_GENM_REPOSITORIO_FILE prd_get_files(T_GENM_REPOSITORIO_FILE o_Repositorio)
        {
            return new T_GENM_REPOSITORIO_FILE_DA().prd_get_files(o_Repositorio);
        }
        public List<T_GENM_REPOSITORIO_FILE> prd_listar_carpetas()
        {
            return new T_GENM_REPOSITORIO_FILE_DA().prd_listar_carpetas();
        }
    }
}
