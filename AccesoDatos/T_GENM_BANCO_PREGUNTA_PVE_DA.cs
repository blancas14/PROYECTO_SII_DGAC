using AccesoDatos.Base;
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

namespace AccesoDatos
{
    public class T_GENM_BANCO_PREGUNTA_PVE_DA : BaseConexion
    {
        public List<T_GENM_BANCO_PREGUNTA_PVE> prd_Search_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE p_Genm_Banco_Pregunta_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_SEARCH_BANCO_PREG_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Banco_Pregunta_Pve.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Cod_Pregunta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Pregunta_Pve.COD_PREGUNTA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Banco_Pregunta_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Banco_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANCO_PREGUNTA_PVE> l_Genm_Banco_Pregunta_Pve = new List<T_GENM_BANCO_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE();
                        o_Genm_Banco_Pregunta_Pve.XID_BANCO_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_BANCO_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Banco_Pregunta_Pve.XID_TEMA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Banco_Pregunta_Pve.COD_PREGUNTA = DataUtil.ObjectToString(dr["COD_PREGUNTA"]);
                        o_Genm_Banco_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_A = DataUtil.ObjectToString(dr["OPCION_A"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_B = DataUtil.ObjectToString(dr["OPCION_B"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_C = DataUtil.ObjectToString(dr["OPCION_C"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_D = DataUtil.ObjectToString(dr["OPCION_D"]);
                        o_Genm_Banco_Pregunta_Pve.RPTA_CORRECTA = DataUtil.ObjectToString(dr["RPTA_CORRECTA"]);
                        o_Genm_Banco_Pregunta_Pve.PUNTAJE = DataUtil.ObjectToInt(dr["PUNTAJE"]);
                        o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Banco_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Banco_Pregunta_Pve.COD_TEMA = DataUtil.ObjectToString(dr["COD_TEMA"]);
                        o_Genm_Banco_Pregunta_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[7].Value));
                        l_Genm_Banco_Pregunta_Pve.Add(o_Genm_Banco_Pregunta_Pve);
                    }

                    cn.Close();

                    return l_Genm_Banco_Pregunta_Pve;
                }
            }
        }

        public T_GENM_BANCO_PREGUNTA_PVE prd_Get_Banco_Pregunta_Pve(string XID_BANCO_PREGUNTA_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_GET_BANCO_PREG_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Banco_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_BANCO_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Banco_Pregunta_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Banco_Pregunta_Pve = new T_GENM_BANCO_PREGUNTA_PVE();
                        o_Genm_Banco_Pregunta_Pve.XID_BANCO_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_BANCO_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Banco_Pregunta_Pve.XID_TEMA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TEMA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Banco_Pregunta_Pve.COD_PREGUNTA = DataUtil.ObjectToString(dr["COD_PREGUNTA"]);
                        o_Genm_Banco_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_A = DataUtil.ObjectToString(dr["OPCION_A"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_B = DataUtil.ObjectToString(dr["OPCION_B"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_C = DataUtil.ObjectToString(dr["OPCION_C"]);
                        o_Genm_Banco_Pregunta_Pve.OPCION_D = DataUtil.ObjectToString(dr["OPCION_D"]);
                        o_Genm_Banco_Pregunta_Pve.RPTA_CORRECTA = DataUtil.ObjectToString(dr["RPTA_CORRECTA"]);
                        o_Genm_Banco_Pregunta_Pve.PUNTAJE = DataUtil.ObjectToInt(dr["PUNTAJE"]);
                        o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Banco_Pregunta_Pve.FLG_FOTOGRAFIA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_FOTOGRAFIA"]));
                        o_Genm_Banco_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Banco_Pregunta_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_INSERT_BANCO_PREG_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Banco_Pregunta_Pve.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Opcion_A", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_A;
                    cmd.Parameters.Add("In_Opcion_B", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_B;
                    cmd.Parameters.Add("In_Opcion_C", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_C;
                    cmd.Parameters.Add("In_Opcion_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_D;
                    cmd.Parameters.Add("In_Rpta_Correcta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.RPTA_CORRECTA;
                    //cmd.Parameters.Add("In_Puntaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.PUNTAJE;
                    cmd.Parameters.Add("In_Url_Fotografia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Banco_Pregunta_Pve(T_GENM_BANCO_PREGUNTA_PVE o_Genm_Banco_Pregunta_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_PVE.PRD_UPDATE_BANCO_PREG_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Banco_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Banco_Pregunta_Pve.XID_BANCO_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tema_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Banco_Pregunta_Pve.XID_TEMA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Opcion_A", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_A;
                    cmd.Parameters.Add("In_Opcion_B", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_B;
                    cmd.Parameters.Add("In_Opcion_C", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_C;
                    cmd.Parameters.Add("In_Opcion_D", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.OPCION_D;
                    cmd.Parameters.Add("In_Rpta_Correcta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.RPTA_CORRECTA;
                    //cmd.Parameters.Add("In_Puntaje", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.PUNTAJE;
                    cmd.Parameters.Add("In_Url_Fotografia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.URL_FOTOGRAFIA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Banco_Pregunta_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Banco_Pregunta_Pve.FEC_ACT;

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
