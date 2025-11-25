using Entidades;
using Oracle.ManagedDataAccess.Client;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_MEDICO_DA : BaseConexion
    {
        public List<T_MAE_MEDICO> Prd_Select_Medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_SELECT_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MEDICO> l_MAE_MEDICO = new List<T_MAE_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO o_MAE_MEDICO = new T_MAE_MEDICO();
                        o_MAE_MEDICO.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_MEDICO.Add(o_MAE_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_MEDICO;
                }
            }
        }

        public List<T_MAE_MEDICO> Prd_Sel_Pag_Medico(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_PAG_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MEDICO> l_MAE_MEDICO = new List<T_MAE_MEDICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO o_T_MAE_MEDICO = new T_MAE_MEDICO();
                        o_T_MAE_MEDICO.ID_MEDICO = DataUtil.ObjectToInt32(dr["ID_MEDICO"]);
                        o_T_MAE_MEDICO.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_MEDICO.DESC_ESPECIALIDAD_MEDICO = dr["DESC_ESPECIALIDAD_MEDICO"].ToString().Trim();
                        o_T_MAE_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_MEDICO.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());                       
                        l_MAE_MEDICO.Add(o_T_MAE_MEDICO);
                    }

                    cn.Close();
                    return l_MAE_MEDICO;
                }
            }
        }

        public T_MAE_MEDICO Prd_Det_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_DET_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_MEDICO.XID_MEDICO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_MEDICO obj_MAE_MEDICO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_MAE_MEDICO = new T_MAE_MEDICO();
                        obj_MAE_MEDICO.ID_MEDICO = 0;
                        obj_MAE_MEDICO.XID_MEDICO = CShrapEncryption.EncryptString(dr["ID_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_MAE_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO = CShrapEncryption.EncryptString(dr["ID_ESPECIALIDAD_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_MAE_MEDICO.DESC_ESPECIALIDAD_MEDICO = dr["DESC_ESPECIALIDAD_MEDICO"].ToString().Trim();
                        obj_MAE_MEDICO.FIRMA = (dr["FIRMA"] == DBNull.Value) ? null : (byte[])dr["FIRMA"];
                        obj_MAE_MEDICO.NOMBRE_FILE = dr["NOMBRE_FILE"].ToString().Trim();
                        obj_MAE_MEDICO.RUTA_FILE = dr["RUTA_FILE"].ToString().Trim();
                        obj_MAE_MEDICO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));       
                    }

                    cn.Close();
                    return obj_MAE_MEDICO;

                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_INSERTA_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Especialidad_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO == null || DataUtil.NullString(o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_MAE_MEDICO.FIRMA;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.RUTA_FILE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_MEDICO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_MEDICO.FEC_REG;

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

        public Dictionary<string, object> Prd_Actualiza_Medico(T_MAE_MEDICO o_MAE_MEDICO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_FICHA_EXAMEN.PRD_ACTUALIZAR_MEDICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Es_Med_Eval", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Id_Med_Evaluador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_MEDICO.XID_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Especialidad_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO == null || DataUtil.NullString(o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_MAE_MEDICO.XID_ESPECIALIDAD_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Firma", OracleDbType.Blob, ParameterDirection.Input).Value = o_MAE_MEDICO.FIRMA;
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.NOMBRE_FILE;
                    cmd.Parameters.Add("In_Ruta_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_MAE_MEDICO.RUTA_FILE;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_MAE_MEDICO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_MEDICO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_MEDICO.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_MEDICO_EVALUADOR> l_MAE_MEDICO_EVALUADOR = new List<T_MAE_MEDICO_EVALUADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MEDICO_EVALUADOR o_T_MAE_MEDICO_EVALUADOR = new T_MAE_MEDICO_EVALUADOR();
                        o_T_MAE_MEDICO_EVALUADOR.ID_MEDICO_EVALUADOR = DataUtil.ObjectToInt32(dr["ID_MEDICO_EVALUADOR"]);
                        l_MAE_MEDICO_EVALUADOR.Add(o_T_MAE_MEDICO_EVALUADOR);
                    }

                    cn.Close();
                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("EsMedicoEvaluador", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("ListaIdMedEval", l_MAE_MEDICO_EVALUADOR);
                    return result;
                }
            }
        }
    }
}
