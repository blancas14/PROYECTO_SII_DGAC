using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_AERODROMO_AUT_DA : BaseConexion
    {
        public List<T_MAE_TIPO_AERODROMO_AUT> PRD_PAG_TIPO_AERODROMO_AUT(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_PAG_TIPO_AERODROMO_AUT", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AERODROMO_AUT> l_MAE_TIPO_AERODROMO_AUT = new List<T_MAE_TIPO_AERODROMO_AUT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AERODROMO_AUT o_T_MAE_TIPO_AERODROMO_AUT = new T_MAE_TIPO_AERODROMO_AUT();
                        o_T_MAE_TIPO_AERODROMO_AUT.XID_TIPO_AERODROMO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_AERODROMO_AUT.ID_TIPO_AERODROMO = DataUtil.ObjectToInt32(dr["ID_TIPO_AERODROMO"]);
                        o_T_MAE_TIPO_AERODROMO_AUT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AERODROMO_AUT.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_AERODROMO_AUT.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_AERODROMO_AUT.Add(o_T_MAE_TIPO_AERODROMO_AUT);
                    }

                    cn.Close();
                    return l_MAE_TIPO_AERODROMO_AUT;
                }
            }
        }
    }
}
