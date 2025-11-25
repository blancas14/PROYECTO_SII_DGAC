using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_PERSONA_LN
    {
        public List<T_MAE_TIPO_PERSONA> prd_Select_Tipo_Persona()
        {
            return new T_MAE_TIPO_PERSONA_DA().prd_Select_Tipo_Persona();
        }
    }
}
