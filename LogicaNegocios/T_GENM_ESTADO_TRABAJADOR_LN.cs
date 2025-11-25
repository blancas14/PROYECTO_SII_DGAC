using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ESTADO_TRABAJADOR_LN
    {
        public List<T_GENM_ESTADO_TRABAJADOR> PRD_PAG_ESTADO_TRABAJADOR(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_ESTADO_TRABAJADOR_DA().PRD_PAG_ESTADO_TRABAJADOR(descripcion, NumPag, CantRegxPag);
        }
    }
}
