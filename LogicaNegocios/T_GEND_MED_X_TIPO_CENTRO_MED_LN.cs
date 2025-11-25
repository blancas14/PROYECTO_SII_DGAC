using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_MED_X_TIPO_CENTRO_MED_LN
    {
        public List<T_GEND_MED_X_TIPO_CENTRO_MED> Prd_Pag_Medico_X_Tipo_Centro_Medico(string descripcion, int idTipoCentroMedico, int idTipoMedico, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_MED_X_TIPO_CENTRO_MED_DA().Prd_Pag_Medico_X_Tipo_Centro_Medico(descripcion, idTipoCentroMedico, idTipoMedico, NumPag, CantRegxPag);
        }
        public T_GEND_MED_X_TIPO_CENTRO_MED Prd_Det_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            return new T_GEND_MED_X_TIPO_CENTRO_MED_DA().Prd_Det_Medico_X_Tipo_Centro_Medico(o_GEND_MED_X_TIPO_CENTRO_MED);
        }
        public Dictionary<string, object> Prd_Insertar_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            return new T_GEND_MED_X_TIPO_CENTRO_MED_DA().Prd_Insertar_Medico_X_Tipo_Centro_Medico(o_GEND_MED_X_TIPO_CENTRO_MED);
        }
        public Dictionary<string, object> Prd_Actualizar_Medico_X_Tipo_Centro_Medico(T_GEND_MED_X_TIPO_CENTRO_MED o_GEND_MED_X_TIPO_CENTRO_MED)
        {
            return new T_GEND_MED_X_TIPO_CENTRO_MED_DA().Prd_Actualizar_Medico_X_Tipo_Centro_Medico(o_GEND_MED_X_TIPO_CENTRO_MED);
        }
    }
}
