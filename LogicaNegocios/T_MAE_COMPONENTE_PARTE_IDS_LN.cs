using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_COMPONENTE_PARTE_IDS_LN
    {
        public List<T_MAE_COMPONENTE_PARTE_IDS> prd_lista_componente_ids()
        {
            return new T_MAE_COMPONENTE_PARTE_IDS_DA().prd_lista_componente_ids();
        }
    }
}
