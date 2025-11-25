using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_TIPO_PAGO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_PAGO> prd_sel_pag_tipo_pago(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_tipo_pago", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_tipo_pago", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_PAGO> l_MAE_TIPO_PAGO = new List<T_MAE_TIPO_PAGO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_PAGO o_T_MAE_TIPO_PAGO = new T_MAE_TIPO_PAGO();
                        o_T_MAE_TIPO_PAGO.XID_TIPO_PAGO = CShrapEncryption.EncryptString(dr["ID_TIPO_PAGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_PAGO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_PAGO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_PAGO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_PAGO.Add(o_T_MAE_TIPO_PAGO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_PAGO;
                }
            }
        }


        public T_MAE_TIPO_PAGO prd_det_tipo_pago(string xid_tipo_pago)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_tipo_pago", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoPago", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_tipo_pago.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_tipo_pago", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_PAGO o_T_MAE_TIPO_PAGO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_MAE_TIPO_PAGO = new T_MAE_TIPO_PAGO();
                        o_T_MAE_TIPO_PAGO.XID_TIPO_PAGO = CShrapEncryption.EncryptString(dr["ID_TIPO_PAGO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_PAGO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_PAGO.PORC_BENEFICIO = Convert.ToDecimal(dr["PORC_BENEFICIO"].ToString().Trim());
                        o_T_MAE_TIPO_PAGO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return o_T_MAE_TIPO_PAGO;
                }
            }
        }


    }
}
