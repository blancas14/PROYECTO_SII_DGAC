using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REPOSITORIO_AMBIENTAL_LN
    {
        public List<T_GENM_REPOSITORIO_AMBIENTAL> prd_listar_archivo_dgac(int ID_PERSONA_NATURAL, string In_Texto, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_REPOSITORIO_AMBIENTAL_DA().prd_listar_archivo_dgac(ID_PERSONA_NATURAL, In_Texto, str_fec_ini, str_fec_fin);
        }
        public Dictionary<string, object> prd_inserta_repositorio(T_GENM_REPOSITORIO_AMBIENTAL o_T_GENM_REPOSITORIO)
        {
            return new T_GENM_REPOSITORIO_AMBIENTAL_DA().prd_inserta_repositorio(o_T_GENM_REPOSITORIO);
        }
        public T_GENM_REPOSITORIO_AMBIENTAL prd_obtener_archivo(string Index)
        {
            return new T_GENM_REPOSITORIO_AMBIENTAL_DA().prd_obtener_archivo(Index);
        }
        public List<T_GENM_REPOSITORIO_AMBIENTAL> prd_listar_archivo_carpetas(int ID_PERSONA_NATURAL, string In_Texto, string str_fec_ini, string str_fec_fin)
        {
            return new T_GENM_REPOSITORIO_AMBIENTAL_DA().prd_listar_archivo_carpetas(ID_PERSONA_NATURAL, In_Texto, str_fec_ini, str_fec_fin);
        }
        public Dictionary<string, object> prd_eliminar_archivo(T_GENM_REPOSITORIO_AMBIENTAL o_T_GENM_REPOSITORIO)
        {
            return new T_GENM_REPOSITORIO_AMBIENTAL_DA().prd_eliminar_archivo(o_T_GENM_REPOSITORIO);
        }
    }
}
