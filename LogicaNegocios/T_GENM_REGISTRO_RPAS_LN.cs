using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_REGISTRO_RPAS_LN
    {
        public List<T_GENM_REGISTRO_RPAS> prd_Search_Registro_Rpas(T_GENM_REGISTRO_RPAS p_Genm_Registro_Rpas, int NumPag, int CantRegxPag)
        {
            return new T_GENM_REGISTRO_RPAS_DA().prd_Search_Registro_Rpas(p_Genm_Registro_Rpas, NumPag, CantRegxPag);
        }

        public T_GENM_REGISTRO_RPAS prd_Get_Registro_Rpas(string XID_REGISTRO_RPAS)
        {
            return new T_GENM_REGISTRO_RPAS_DA().prd_Get_Registro_Rpas(XID_REGISTRO_RPAS);
        }

        public Dictionary<string, object> prd_Send_Registro_Rpas(T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas)
        {
            return new T_GENM_REGISTRO_RPAS_DA().prd_Send_Registro_Rpas(o_Genm_Registro_Rpas);
        }

        public T_GENM_REGISTRO_RPAS prd_Get_Registro_Rpas_Por_Numero(string NUMERO_REGISTRO)
        {
            return new T_GENM_REGISTRO_RPAS_DA().prd_Get_Registro_Rpas_Por_Numero(NUMERO_REGISTRO);
        }

        public Dictionary<string, object> prd_Disable_Registro_Rpas(T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas)
        {
            return new T_GENM_REGISTRO_RPAS_DA().prd_Disable_Registro_Rpas(o_Genm_Registro_Rpas);
        }
    }
}
