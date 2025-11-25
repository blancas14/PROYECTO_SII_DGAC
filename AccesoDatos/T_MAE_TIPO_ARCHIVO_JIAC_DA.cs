using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_TIPO_ARCHIVO_JIAC_DA : BaseConexion
    {
        public List<T_MAE_TIPO_ARCHIVO_JIAC> prd_select_tipo_AchivoJIAC(string DESCRIPCION, int page, int PageSIze)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_LISTA_TIPO_ARCHIVO_DIGITAL", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2,ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = PageSIze;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ARCHIVO_JIAC> l_MAE_TIPO_ARCHIVO_JIAC = new List<T_MAE_TIPO_ARCHIVO_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_JIAC o_T_MAE_EXPEDIENTE = new T_MAE_TIPO_ARCHIVO_JIAC();
                        o_T_MAE_EXPEDIENTE.XID_TIPO_ARCHIVO_JIAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ARCHIVO_JIAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_EXPEDIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_EXPEDIENTE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_EXPEDIENTE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_ARCHIVO_JIAC.Add(o_T_MAE_EXPEDIENTE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ARCHIVO_JIAC;
                }
            }
        }

        public T_MAE_TIPO_ARCHIVO_JIAC prd_det_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_MAE_TIPO_ARCHIVO_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_TArchivoJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoArchivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_ARCHIVO_JIAC.XID_TIPO_ARCHIVO_JIAC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_TipoArchivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_ARCHIVO_JIAC obj_TMAE_TIPO_ARCHIVO_JIAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC();
                        obj_TMAE_TIPO_ARCHIVO_JIAC.ID_TIPO_ARCHIVO_JIAC = 0;
                        obj_TMAE_TIPO_ARCHIVO_JIAC.XID_TIPO_ARCHIVO_JIAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ARCHIVO_JIAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_ARCHIVO_JIAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_ARCHIVO_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_ARCHIVO_JIAC.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_ARCHIVO_JIAC;

                }
            }
        }


        public Dictionary<string, object> prd_inserta_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_TMAE_TIPO_ARCHIVO_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_TArchivoJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_ARCHIVO_JIAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_TArchivoJIAC(T_MAE_TIPO_ARCHIVO_JIAC o_TMAE_TIPO_ARCHIVO_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_TArchivoJIAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TArchivoJIAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_ARCHIVO_JIAC.XID_TIPO_ARCHIVO_JIAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_ARCHIVO_JIAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ARCHIVO_JIAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
