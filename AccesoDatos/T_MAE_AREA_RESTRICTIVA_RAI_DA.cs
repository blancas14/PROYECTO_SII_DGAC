using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_AREA_RESTRICTIVA_RAI_DA : BaseConexion
    {
        public List<T_MAE_AREA_RESTRICTIVA_RAI> prd_sel_pag_AreaRestrictiva(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_sel_pag_AreaRestrictiva", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_AreaRestrictiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AREA_RESTRICTIVA_RAI> l_MAE_AREA_RESTRICTIVA_RAI = new List<T_MAE_AREA_RESTRICTIVA_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AREA_RESTRICTIVA_RAI o_T_MAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI();
                        o_T_MAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI = CShrapEncryption.EncryptString(dr["ID_AREA_RESTRICTIVA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_AREA_RESTRICTIVA_RAI.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_AREA_RESTRICTIVA_RAI.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_AREA_RESTRICTIVA_RAI.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_AREA_RESTRICTIVA_RAI.Add(o_T_MAE_AREA_RESTRICTIVA_RAI);
                    }

                    cn.Close();
                    return l_MAE_AREA_RESTRICTIVA_RAI;
                }
            }
        }


        public T_MAE_AREA_RESTRICTIVA_RAI prd_det_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_det_AreaRestrictiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_AreaRestrictiva", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_AreaRestrictiva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_AREA_RESTRICTIVA_RAI obj_TMAE_AREA_RESTRICTIVA_RAI = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI();
                        obj_TMAE_AREA_RESTRICTIVA_RAI.ID_AREA_RESTRICTIVA_RAI = 0;
                        obj_TMAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI = CShrapEncryption.EncryptString(dr["ID_AREA_RESTRICTIVA_RAI"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AREA_RESTRICTIVA_RAI.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_AREA_RESTRICTIVA_RAI.DESC_CT = DataUtil.ObjectToStringTryParse(dr["DESC_CT"]);
                        obj_TMAE_AREA_RESTRICTIVA_RAI.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA"]);
                        obj_TMAE_AREA_RESTRICTIVA_RAI.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_AREA_RESTRICTIVA_RAI.FLG_EDITAR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_EDITAR"].ToString().Trim()));
                        obj_TMAE_AREA_RESTRICTIVA_RAI.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_AREA_RESTRICTIVA_RAI;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_inserta_AreaRestrictiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_MAE_AREA_RESTRICTIVA_RAI.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_AREA_RESTRICTIVA_RAI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.FEC_ACT;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_AreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_actualiza_AreaRestrictiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_AreaRestrictiva", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_MAE_AREA_RESTRICTIVA_RAI.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_AREA_RESTRICTIVA_RAI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_AREA_RESTRICTIVA_RAI.FEC_ACT;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }
    }
}
