using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_MENSAJE_PUBLICACION_LN
    {
        public Dictionary<string, object> prd_inserta_comentario(T_GENM_MENSAJE_PUBLICACION o_Comentario)
        {
            return new T_GENM_MENSAJE_PUBLICACION_DA().prd_inserta_comentario(o_Comentario);
        }
    }
}
