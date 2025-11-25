using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRANSACCION_RPAS_LN
    {
        public Dictionary<string, object> prd_Start_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Start_Transaccion_Rpas(o_Genm_Transaccion_Rpas);
        }

        public Dictionary<string, object> prd_End_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_End_Transaccion_Rpas(o_Genm_Transaccion_Rpas);
        }

        public T_GENM_TRANSACCION_RPAS prd_Select_Transaccion_Rpas(string XID_TRANSACCION_RPAS)
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Select_Transaccion_Rpas(XID_TRANSACCION_RPAS);
        }

        public List<T_GENM_PAIS> prd_Select_Pais()
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Select_Pais();
        }

        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Select_Tipo_Motor_Rpas()
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Select_Tipo_Motor_Rpas();
        }

        public List<T_MAE_MARCA_RPAS> prd_Select_Marca_Rpas()
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Select_Marca_Rpas();
        }

        public List<T_MAE_MODELO_RPAS> prd_Select_Modelo_Rpas(string XID_MARCA_RPAS)
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Select_Modelo_Rpas(XID_MARCA_RPAS);
        }

        public Dictionary<string, object> prd_Update_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            return new T_GENM_TRANSACCION_RPAS_DA().prd_Update_Transaccion_Rpas(o_Genm_Transaccion_Rpas);
        }
    }
}
