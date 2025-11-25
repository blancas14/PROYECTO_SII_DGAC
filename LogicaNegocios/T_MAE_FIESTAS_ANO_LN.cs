using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_FIESTAS_ANO_LN
    {
        public List<T_MAE_FIESTAS_ANO> prd_select_fiesta_ano()
        {
            return new T_MAE_FIESTAS_ANO_DA().prd_select_fiesta_ano();
        }
        public List<T_MAE_FIESTAS_ANO> prd_pagina_fiesta_ano(T_MAE_FIESTAS_ANO sFiestas_Ano)
        {
            return new T_MAE_FIESTAS_ANO_DA().prd_pagina_fiesta_ano(sFiestas_Ano);
        }
        public T_MAE_FIESTAS_ANO prd_obtener_fiestas_ano(int ID_FIESTAS_ANO)
        {
            return new T_MAE_FIESTAS_ANO_DA().prd_obtener_fiesta_ano(ID_FIESTAS_ANO);
        }
        public Dictionary<string, object> prd_inserta_fiesta_ano(T_MAE_FIESTAS_ANO oFiestas_Ano)
        {
            return new T_MAE_FIESTAS_ANO_DA().prd_inserta_fiesta_ano(oFiestas_Ano);
        }
        public Dictionary<string, object> prd_modifica_fiesta_ano(T_MAE_FIESTAS_ANO oFiestas_Ano)
        {
            return new T_MAE_FIESTAS_ANO_DA().prd_modifica_fiesta_ano(oFiestas_Ano);
        }
    }
}
