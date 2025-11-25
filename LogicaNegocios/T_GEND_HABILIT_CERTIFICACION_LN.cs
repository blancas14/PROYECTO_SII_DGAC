using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace LogicaNegocios
{
    public class T_GEND_HABILIT_CERTIFICACION_LN
    {
        public Dictionary<string, object> prd_inserta_gend_habilit_certificacion(T_GEND_HABILIT_CERTIFICACION o_TGEND_HABILIT_CERTIFICACION)
        {
            return new T_GEND_HABILIT_CERTIFICACION_DA().prd_inserta_gend_habilit_certificacion(o_TGEND_HABILIT_CERTIFICACION);
        }
    }
}
