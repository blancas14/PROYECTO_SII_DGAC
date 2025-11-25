using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_PER_JUR_CIUDA_GIRO_AVSE_LN
    {
        public Dictionary<string, object> prd_inserta_asosiacion_avsec(T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Gend_Per_Jur_Ciuda_Giro_Avse)
        {
            return new T_GEND_PER_JUR_CIUDA_GIRO_AVSE_DA().prd_inserta_asosiacion_avsec(o_T_Gend_Per_Jur_Ciuda_Giro_Avse);
        }

        public Dictionary<string, object> prd_actualiza_asosiacion_avsec(T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_Gend_Per_Jur_Ciuda_Giro_Avse)
        {
            return new T_GEND_PER_JUR_CIUDA_GIRO_AVSE_DA().prd_actualiza_asosiacion_avsec(o_T_Gend_Per_Jur_Ciuda_Giro_Avse);
        }
    }
}
