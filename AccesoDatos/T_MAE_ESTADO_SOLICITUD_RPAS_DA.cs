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
    public class T_MAE_ESTADO_SOLICITUD_RPAS_DA : BaseConexion
    {
        public List<T_MAE_ESTADO_SOLICITUD_RPAS> PRD_PAG_ESTADO_RPAS(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAG_ESTADO_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Estado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_SOLICITUD_RPAS> l_MAE_ESTADO_SOLICITUD_RPAS = new List<T_MAE_ESTADO_SOLICITUD_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_SOLICITUD_RPAS o_MAE_ESTADO_SOLICITUD_RPAS = new T_MAE_ESTADO_SOLICITUD_RPAS();
                        o_MAE_ESTADO_SOLICITUD_RPAS.ID_ESTADO_SOLICITUD_RPAS = DataUtil.ObjectToInt32(dr["ID_ESTADO_SOLICITUD_RPAS"]);
                        o_MAE_ESTADO_SOLICITUD_RPAS.XID_ESTADO_SOLICITUD_RPAS = CShrapEncryption.EncryptString(dr["ID_ESTADO_SOLICITUD_RPAS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_ESTADO_SOLICITUD_RPAS.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);
                        o_MAE_ESTADO_SOLICITUD_RPAS.COLOR = DataUtil.NullString(dr["COLOR"]);
                        o_MAE_ESTADO_SOLICITUD_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_MAE_ESTADO_SOLICITUD_RPAS.DESCRIPCION_ESTADO = o_MAE_ESTADO_SOLICITUD_RPAS.FLG_ESTADO ? "Activo" : "Inactivo";
                        o_MAE_ESTADO_SOLICITUD_RPAS.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ESTADO_SOLICITUD_RPAS.Add(o_MAE_ESTADO_SOLICITUD_RPAS);
                    }

                    cn.Close();
                    return l_MAE_ESTADO_SOLICITUD_RPAS;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_estado(T_MAE_ESTADO_SOLICITUD_RPAS objEstado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.prd_actualiza_estado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objEstado.XID_ESTADO_SOLICITUD_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objEstado.COLOR);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objEstado.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objEstado.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters["Out_Flg_Result"].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters["Out_Message"].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
