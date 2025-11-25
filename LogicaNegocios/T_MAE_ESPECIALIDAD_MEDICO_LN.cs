using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_ESPECIALIDAD_MEDICO_LN
    {
        public List<T_MAE_ESPECIALIDAD_MEDICO> Prd_Select_Especialidad_Medico()
        {
            return new T_MAE_ESPECIALIDAD_MEDICO_DA().Prd_Select_Especialidad_Medico();
        }
        public List<T_MAE_ESPECIALIDAD_MEDICO> Prd_Sel_Pag_Especialidad_Medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_ESPECIALIDAD_MEDICO_DA().Prd_Sel_Pag_Especialidad_Medico(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_ESPECIALIDAD_MEDICO Prd_Det_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO)
        {
            return new T_MAE_ESPECIALIDAD_MEDICO_DA().Prd_Det_Especialidad_Medico(o_MAE_ESPECIALIDAD_MEDICO);
        }
        public Dictionary<string, object> Prd_Inserta_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO)
        {
            return new T_MAE_ESPECIALIDAD_MEDICO_DA().Prd_Inserta_Especialidad_Medico(o_MAE_ESPECIALIDAD_MEDICO);
        }
        public Dictionary<string, object> Prd_Actualiza_Especialidad_Medico(T_MAE_ESPECIALIDAD_MEDICO o_MAE_ESPECIALIDAD_MEDICO)
        {
            return new T_MAE_ESPECIALIDAD_MEDICO_DA().Prd_Actualiza_Especialidad_Medico(o_MAE_ESPECIALIDAD_MEDICO);
        }
    }
}
