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
    public class T_MAE_TIPO_DOC_TRAMITE_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_tipo_tramite(T_MAE_TIPO_DOC_TRAMITE o_TMAE_TIPO_DOC_TRAMITE)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using(OracleCommand cmd =new OracleCommand ("PCK_JUNTA_INFRACCIONES.prd_inserta_tipo_tramite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_DOC_TRAMITE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.FEC_ACT;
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

        public Dictionary<string, object> prd_actualiza_tipo_tramite(T_MAE_TIPO_DOC_TRAMITE o_TMAE_TIPO_DOC_TRAMITE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_tipo_tramite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_DOC_TRAMITE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_DOC_TRAMITE.FEC_ACT;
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

        public T_MAE_TIPO_DOC_TRAMITE prd_det_tipo_tramite(T_MAE_TIPO_DOC_TRAMITE o_TMAE_TIPO_DOC_TRAMITE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_tipo_tramite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Tramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_DOC_TRAMITE obj_TMAE_TIPO_DOC_TRAMITE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                        obj_TMAE_TIPO_DOC_TRAMITE.ID_TIPO_DOC_TRAMITE = 0;
                        obj_TMAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_DOC_TRAMITE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_DOC_TRAMITE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_DOC_TRAMITE.DESCRIPCION_ESTADO = dr["DESCRIPCION_ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_DOC_TRAMITE;

                }
            }
        }

        public List<T_MAE_TIPO_DOC_TRAMITE> prd_select_tipo_doc_tramite()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_tipo_tramite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Tramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOC_TRAMITE> l_MAE_TIPO_DOC_TRAMITE = new List<T_MAE_TIPO_DOC_TRAMITE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOC_TRAMITE o_TMAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                        o_TMAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_DOC_TRAMITE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_DOC_TRAMITE.Add(o_TMAE_TIPO_DOC_TRAMITE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOC_TRAMITE;
                }
            }
        }


        public List<T_MAE_TIPO_DOC_TRAMITE> prd_sel_pag_tipo_tramite(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_tipo_tramite", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Tramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_DOC_TRAMITE> l_MAE_TIPO_DOC_TRAMITE = new List<T_MAE_TIPO_DOC_TRAMITE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOC_TRAMITE o_T_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                        o_T_MAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_DOC_TRAMITE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_DOC_TRAMITE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_DOC_TRAMITE.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_DOC_TRAMITE.Add(o_T_MAE_TIPO_DOC_TRAMITE);
                    }

                    cn.Close();
                    return l_MAE_TIPO_DOC_TRAMITE;
                }
            }
        }

        public List<T_MAE_TIPO_TRAMITE> prd_select_tipo_tramite()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_tipo_tramite", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tramite", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_TRAMITE> l_TIPO_TRAMITE = new List<T_MAE_TIPO_TRAMITE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_TRAMITE o_TMAE_TIPO_TRAMITE = new T_MAE_TIPO_TRAMITE();
                        o_TMAE_TIPO_TRAMITE.XID_TIPO = CShrapEncryption.EncryptString(dr["ID_TIPO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_TRAMITE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TIPO_TRAMITE.Add(o_TMAE_TIPO_TRAMITE);
                    }

                    cn.Close();
                    return l_TIPO_TRAMITE;

                }
            }
        }


    }
}
