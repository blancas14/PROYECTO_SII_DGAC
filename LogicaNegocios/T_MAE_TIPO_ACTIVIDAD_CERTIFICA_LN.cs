using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN
    {
        public List<T_MAE_TIPO_ACTIVIDAD_CERTIFICA> PRD_SEL_PAG_TIPO_ACT_CERTIF(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_DA().PRD_SEL_PAG_TIPO_ACT_CERTIF(descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_ACTIVIDAD_CERTIFICA PRD_DET_TIPO_ACTIVIDAD_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            return new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_DA().PRD_DET_TIPO_ACTIVIDAD_CERT(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);
        }
        public Dictionary<string, object> PR_INSERT_ACTIVIDAD_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_TMAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            return new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_DA().PR_INSERT_ACTIVIDAD_CERT(o_TMAE_TIPO_ACTIVIDAD_CERTIFICA);
        }
        public Dictionary<string, object> PRD_ACTUALIZA_TIPO_ACT_CERT(T_MAE_TIPO_ACTIVIDAD_CERTIFICA o_MAE_TIPO_ACTIVIDAD_CERTIFICA)
        {
            return new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_DA().PRD_ACTUALIZA_TIPO_ACT_CERT(o_MAE_TIPO_ACTIVIDAD_CERTIFICA);
        }
           
    }
}
