using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_RESPONSABLE_INSP_MEDICO_LN
    {
        public List<T_GEND_RESPONSABLE_INSP_MEDICO> prd_lista_responsable_medico(string Index)
        {
            return new T_GEND_RESPONSABLE_INSP_MEDICO_DA().prd_lista_responsable_medico(Index);
        }
    }
}
