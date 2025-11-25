using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GEND_RESPUESTA_CIAA_LN
    {
        public Dictionary<string, object> prd_inserta_res_ciaa(T_GEND_RESPUESTA_CIAA o_Respuesta, XElement xEleArchivo)
        {
            return new T_GEND_RESPUESTA_CIAA_DA().prd_inserta_res_ciaa(o_Respuesta, xEleArchivo);
        }

        public List<T_GEND_RESPUESTA_CIAA> prd_select_res_ciaa(string Index)
        {
            return new T_GEND_RESPUESTA_CIAA_DA().prd_select_res_ciaa(Index);
        }
    }
}
