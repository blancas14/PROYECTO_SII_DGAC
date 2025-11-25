using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PASOS_EVAL_PRACTICA_LN
    {
        public T_GENM_PASOS_EVAL_PRACTICA prd_sel_pasos_evaluacion(string Index)
        {
            return new T_GENM_PASOS_EVAL_PRACTICA_DA().prd_sel_pasos_evaluacion(Index);
        }
    }
}
