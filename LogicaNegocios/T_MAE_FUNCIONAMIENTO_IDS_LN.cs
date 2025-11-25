using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FUNCIONAMIENTO_IDS_LN
    {
        public List<T_MAE_FUNCIONAMIENTO_IDS> prd_lista_funcionamiento_ids()
        {
            return new T_MAE_FUNCIONAMIENTO_IDS_DA().prd_lista_funcionamiento_ids();
        }
    }
}
