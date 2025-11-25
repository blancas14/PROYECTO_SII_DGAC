using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CURSO_LN
    {
        public List<T_MAE_CURSO> prd_lista_curso()
        {
            return new T_MAE_CURSO_DA().prd_lista_curso();
        }
        public List<T_MAE_CURSO> prd_pagina_cursos(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_CURSO_DA().prd_pagina_cursos(In_Descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_CURSO prd_detalle_curso(T_MAE_CURSO o_MAE_INSTRUCCION)
        {
            return new T_MAE_CURSO_DA().prd_detalle_curso(o_MAE_INSTRUCCION);
        }
        public Dictionary<string, object> prd_inserta_curso(T_MAE_CURSO o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_CURSO_DA().prd_inserta_curso(o_MAE_ESFERA_INSTRUCCION);
        }
        public Dictionary<string, object> prd_update_curso(T_MAE_CURSO o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_CURSO_DA().prd_update_curso(o_MAE_ESFERA_INSTRUCCION);
        }
    }
}
