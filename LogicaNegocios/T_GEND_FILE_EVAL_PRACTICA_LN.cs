using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_FILE_EVAL_PRACTICA_LN
    {
        public T_GEND_FILE_EVAL_PRACTICA prd_obtener_archivo(string Index)
        {
            return new T_GEND_FILE_EVAL_PRACTICA_DA().prd_obtener_archivo(Index);
        }
    }
}
