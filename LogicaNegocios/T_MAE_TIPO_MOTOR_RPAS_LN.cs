using AccesoDatos;
using Entidades;
using System.Collections.Generic;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_MOTOR_RPAS_LN
    {
        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Search_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS p_Mae_Tipo_Motor_Rpas, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_MOTOR_RPAS_DA().prd_Search_Tipo_Motor_Rpas(p_Mae_Tipo_Motor_Rpas, NumPag, CantRegxPag);
        }

        public T_MAE_TIPO_MOTOR_RPAS prd_Get_Tipo_Motor_Rpas(string XID_CATEGORIA_PVE)
        {
            return new T_MAE_TIPO_MOTOR_RPAS_DA().prd_Get_Tipo_Motor_Rpas(XID_CATEGORIA_PVE);
        }

        public Dictionary<string, object> prd_Insert_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas)
        {
            return new T_MAE_TIPO_MOTOR_RPAS_DA().prd_Insert_Tipo_Motor_Rpas(o_Mae_Tipo_Motor_Rpas);
        }

        public Dictionary<string, object> prd_Update_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas)
        {
            return new T_MAE_TIPO_MOTOR_RPAS_DA().prd_Update_Tipo_Motor_Rpas(o_Mae_Tipo_Motor_Rpas);
        }

        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Select_Tipo_Motor_Rpas()
        {
            return new T_MAE_TIPO_MOTOR_RPAS_DA().prd_Select_Tipo_Motor_Rpas();
        }
    }
}
