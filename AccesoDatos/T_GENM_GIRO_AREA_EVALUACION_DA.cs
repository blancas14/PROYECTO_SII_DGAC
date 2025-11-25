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
    public class T_GENM_GIRO_AREA_EVALUACION_DA : BaseConexion
    {
        public List<T_GENM_GIRO_AREA_EVALUACION> prd_sel_pag_GiroAreaEvaluacion(string XID_GIRO, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_sel_pag_GiroAreaEvaluacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    if (XID_GIRO.Trim().Length == 0) XID_GIRO = "0";
                    else XID_GIRO = CShrapEncryption.DecryptString(XID_GIRO.Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_GIRO.Trim());
                    cmd.Parameters.Add("Out_Cur_GiroAreaEvaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO_AREA_EVALUACION> l_GENM_GIRO_AREA_EVALUACION = new List<T_GENM_GIRO_AREA_EVALUACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO_AREA_EVALUACION o_T_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_GIRO_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        o_T_GENM_GIRO_AREA_EVALUACION.DESC_AREA_EVALUACION = dr["DESC_EVALUACION"].ToString().Trim();
                        o_T_GENM_GIRO_AREA_EVALUACION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_GIRO_AREA_EVALUACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_GIRO_AREA_EVALUACION.Add(o_T_GENM_GIRO_AREA_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_GIRO_AREA_EVALUACION;
                }
            }
        }

        public Dictionary<string, object> prd_insert_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_TGENM_GIRO_AREA_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_insert_GiroAreaEvaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_GIRO_AREA_EVALUACION.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_AreaEvaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_GIRO_AREA_EVALUACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.FEC_ACT;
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

        public Dictionary<string, object> prd_Update_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_TGENM_GIRO_AREA_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Update_GiroAreaEvaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro_AreaEvaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_GIRO_AREA_EVALUACION.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_AreaEvaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_GIRO_AREA_EVALUACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_GIRO_AREA_EVALUACION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_GIRO_AREA_EVALUACION prd_Det_GiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Det_GiroAreaEvaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro_AreaEvaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_GiroAreaEvaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_GIRO_AREA_EVALUACION obj_GENM_GIRO_AREA_EVALUACION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                        obj_GENM_GIRO_AREA_EVALUACION.ID_GIRO_AREA_EVALUACION = 0;
                        obj_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_GIRO_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_GIRO_AREA_EVALUACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_GIRO_AREA_EVALUACION.DESC_AREA_EVALUACION = dr["DESC_GIRO_AREA"].ToString().Trim();
                        obj_GENM_GIRO_AREA_EVALUACION.FLG_ESTADO = Convert.ToBoolean( Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_GENM_GIRO_AREA_EVALUACION;

                }
            }
        }

        public List<T_GENM_GIRO_AREA_EVALUACION> prd_MSelectListaVerificacion(T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_MSelectListaVerificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_GIRO_AREA_EVALUACION.XID_GIRO.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Area", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO_AREA_EVALUACION> l_GENM_GIRO_AREA_EVALUACION = new List<T_GENM_GIRO_AREA_EVALUACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO_AREA_EVALUACION o_T_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_GIRO_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_GIRO_AREA_EVALUACION.DESC_AREA_EVALUACION = dr["DESC_AREA_EVALUACION"].ToString().Trim();
                        o_T_GENM_GIRO_AREA_EVALUACION.TAG_AREA_EVALUACION = dr["TAG_AREA_EVALUACION"].ToString().Trim();

                        l_GENM_GIRO_AREA_EVALUACION.Add(o_T_GENM_GIRO_AREA_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_GIRO_AREA_EVALUACION;

                }
            }
        }


        public List<T_GENM_GIRO_AREA_EVALUACION> prd_SelectAreaEvaluacion(string Id_Id_ProcesoCertificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_SelectAreaEvaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Id_ProcesoCertificacion.ToString().Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_AreasConocimiento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION = null;
                    List<T_GENM_GIRO_AREA_EVALUACION> L_GENM_GIRO_AREA_EVALUACION = new List<T_GENM_GIRO_AREA_EVALUACION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                        o_GENM_GIRO_AREA_EVALUACION.XID_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_AREA_EVALUACION"].ToString().Trim(),VariablesWeb.AuthKey);
                        o_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = CShrapEncryption.EncryptString(dr["ID_GIRO_AREA_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_GIRO_AREA_EVALUACION.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_GIRO_AREA_EVALUACION.DESC_AREA_EVALUACION = dr["DESC_AREA"].ToString().Trim();
                        L_GENM_GIRO_AREA_EVALUACION.Add(o_GENM_GIRO_AREA_EVALUACION);
                    }
                    cn.Close();
                    return L_GENM_GIRO_AREA_EVALUACION;

                }
            }
        }

    }
}

