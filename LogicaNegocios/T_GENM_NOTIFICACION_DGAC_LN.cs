using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIFICACION_DGAC_LN
    {
        public List<T_GENM_NOTIFICACION_DGAC> prd_get_notificacion_dgac(int In_Tipo)
        {
            return new T_GENM_NOTIFICACION_DGAC_DA().prd_get_notificacion_dgac(In_Tipo);
        }
        public T_GENM_NOTIFICACION_DGAC prd_lista_notificacion_dgac(int In_Tipo)
        {
            return new T_GENM_NOTIFICACION_DGAC_DA().prd_lista_notificacion_dgac(In_Tipo);
        }
    }
}
