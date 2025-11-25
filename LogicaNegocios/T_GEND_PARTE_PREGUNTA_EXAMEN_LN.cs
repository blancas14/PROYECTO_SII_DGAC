using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PARTE_PREGUNTA_EXAMEN_LN
    {
        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> prd_Search_Parte_Pregunta_Examen(T_GEND_PARTE_PREGUNTA_EXAMEN p_Gend_Parte_Pregunta_Examen)
        {
            return new T_GEND_PARTE_PREGUNTA_EXAMEN_DA().prd_Search_Parte_Pregunta_Examen(p_Gend_Parte_Pregunta_Examen);
        }

        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> prd_Select_Parte_Pregunta_Examen(string XID_PREGUNTA_EXAMEN_PVE)
        {
            return new T_GEND_PARTE_PREGUNTA_EXAMEN_DA().prd_Select_Parte_Pregunta_Examen(XID_PREGUNTA_EXAMEN_PVE);
        }
    }
}
