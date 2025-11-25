using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MEDICO_LN
    {
        public List<T_MAE_MEDICO> Prd_Select_Medico()
        {
            return new T_MAE_MEDICO_DA().Prd_Select_Medico();
        }
        public List<T_MAE_MEDICO> Prd_Sel_Pag_Medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_MEDICO_DA().Prd_Sel_Pag_Medico(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_MEDICO Prd_Det_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            return new T_MAE_MEDICO_DA().Prd_Det_Medico(o_MAE_MEDICO);
        }
        public Dictionary<string, object> Prd_Inserta_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            return new T_MAE_MEDICO_DA().Prd_Inserta_Medico(o_MAE_MEDICO);
        }
        public Dictionary<string, object> Prd_Actualiza_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            return new T_MAE_MEDICO_DA().Prd_Actualiza_Medico(o_MAE_MEDICO);
        }
    }
}
