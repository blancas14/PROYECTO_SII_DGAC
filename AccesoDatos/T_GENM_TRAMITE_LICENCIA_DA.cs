using Entidades.Helpers;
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
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GENM_TRAMITE_LICENCIA_DA : BaseConexion
    {
        public List<T_GENM_TRAMITE_LICENCIA> prd_Search_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA p_Genm_Tramite_Licencia, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_SEARCH_TRAMITE_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Tramite_Licencia.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Genm_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA);
                    cmd.Parameters.Add("In_Id_Tipo_habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Tramite_Licencia.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Tramite_Licencia.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Grupo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Genm_Tramite_Licencia.ID_GRUPO_TRAMITE_LICENCIA);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Tramite_Licencia.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Tramite_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRAMITE_LICENCIA> l_Genm_Tramite_Licencia = new List<T_GENM_TRAMITE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA();
                        o_Genm_Tramite_Licencia.XID_TRAMITE_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRAMITE_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA = DataUtil.ObjectToInt(dr["ID_TIPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_HABILITACION_LIC"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.ID_GRUPO_TRAMITE_LICENCIA = DataUtil.ObjectToInt(dr["ID_GRUPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.XFECHA_ENTREGA = DataUtil.ObjectToString(dr["FECHA_ENTREGA"]);
                        o_Genm_Tramite_Licencia.TIEMPO = DataUtil.ObjectToInt(dr["TIEMPO"]);
                        o_Genm_Tramite_Licencia.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_TRAMITE_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_HABILITACION_LIC = DataUtil.ObjectToString(dr["DESC_TIPO_HABILITACION_LIC"]);
                        o_Genm_Tramite_Licencia.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Tramite_Licencia.DESC_GRUPO_TRAMITE_LICENCIA = DataUtil.ObjectToString(dr["DESC_GRUPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.FLG_TRAMITE_ONLINE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_TRAMITE_ONLINE"]));
                        o_Genm_Tramite_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Tramite_Licencia.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[10].Value));
                        l_Genm_Tramite_Licencia.Add(o_Genm_Tramite_Licencia);
                    }

                    cn.Close();

                    return l_Genm_Tramite_Licencia;
                }
            }
        }

        public T_GENM_TRAMITE_LICENCIA prd_Get_Tramite_Licencia(string XID_TRAMITE_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_GET_TRAMITE_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_TRAMITE_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tramite_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Tramite_Licencia = new T_GENM_TRAMITE_LICENCIA();
                        o_Genm_Tramite_Licencia.XID_TRAMITE_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRAMITE_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA = DataUtil.ObjectToInt(dr["ID_TIPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.XID_HABILITACION_LIC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_HABILITACION_LIC"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Tramite_Licencia.ID_GRUPO_TRAMITE_LICENCIA = DataUtil.ObjectToInt(dr["ID_GRUPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.XFECHA_ENTREGA = DataUtil.ObjectToString(dr["FECHA_ENTREGA"]);
                        o_Genm_Tramite_Licencia.TIEMPO = DataUtil.ObjectToInt(dr["TIEMPO"]);
                        o_Genm_Tramite_Licencia.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_TRAMITE_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.DESC_TIPO_HABILITACION_LIC = DataUtil.ObjectToString(dr["DESC_TIPO_HABILITACION_LIC"]);
                        o_Genm_Tramite_Licencia.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Tramite_Licencia.DESC_GRUPO_TRAMITE_LICENCIA = DataUtil.ObjectToString(dr["DESC_GRUPO_TRAMITE_LICENCIA"]);
                        o_Genm_Tramite_Licencia.FLG_TRAMITE_ONLINE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_TRAMITE_ONLINE"]));
                        o_Genm_Tramite_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Tramite_Licencia;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_INSERT_TRAMITE_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Tramite_Licencia.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA;
                    cmd.Parameters.Add("In_Id_habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Tramite_Licencia.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Tramite_Licencia.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Grupo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_GRUPO_TRAMITE_LICENCIA;
                    cmd.Parameters.Add("In_Fecha_Entrega", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.XFECHA_ENTREGA;
                    cmd.Parameters.Add("In_Tiempo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.TIEMPO;
                    cmd.Parameters.Add("In_Flg_Tramite_Online", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Tramite_Licencia.FLG_TRAMITE_ONLINE);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Tramite_Licencia(T_GENM_TRAMITE_LICENCIA o_Genm_Tramite_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_UPDATE_TRAMITE_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Tramite_Licencia.XID_TRAMITE_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Tramite_Licencia.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Tramite_Licencia.XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_TIPO_TRAMITE_LICENCIA;
                    cmd.Parameters.Add("In_Id_habilitacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Tramite_Licencia.XID_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Tramite_Licencia.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Grupo_Tramite_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_GRUPO_TRAMITE_LICENCIA;
                    cmd.Parameters.Add("In_Fecha_Entrega", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.XFECHA_ENTREGA;
                    cmd.Parameters.Add("In_Tiempo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.TIEMPO;
                    cmd.Parameters.Add("In_Flg_Tramite_Online", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Tramite_Licencia.FLG_TRAMITE_ONLINE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Tramite_Licencia.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Tramite_Licencia.FEC_ACT;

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

        public List<T_GENM_PERSONAL_AERONAUTICO> prd_Select_Personal_Aeronautico(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_LICENCIA.PRD_SEL_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO;
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONAL_AERONAUTICO> l_Genm_Personal_Aeronautico = new List<T_GENM_PERSONAL_AERONAUTICO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONAL_AERONAUTICO o_Genm_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();
                        o_Genm_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), VariablesWeb.AuthKey);
                        o_Genm_Personal_Aeronautico.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        l_Genm_Personal_Aeronautico.Add(o_Genm_Personal_Aeronautico);
                    }

                    cn.Close();

                    return l_Genm_Personal_Aeronautico;
                }
            }
        }
    }
}
