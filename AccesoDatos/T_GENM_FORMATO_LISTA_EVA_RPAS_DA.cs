using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.DataAccess.Client;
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
    public class T_GENM_FORMATO_LISTA_EVA_RPAS_DA: BaseConexion
    {
        public List<T_GENM_FORMATO_LISTA_EVA_RPAS> PRD_PAG_FORMATO_LISTA_RPAS(string Codigo, string Ntc, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_PAG_FORMATO_LISTA_RPAS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = Codigo.Trim().ToUpper();
                    cmd.Parameters.Add("In_Ntc", OracleDbType.Varchar2, ParameterDirection.Input).Value = Ntc.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Formato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FORMATO_LISTA_EVA_RPAS> l_GENM_FORMATO_LISTA = new List<T_GENM_FORMATO_LISTA_EVA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO_LISTA_EVA_RPAS = new T_GENM_FORMATO_LISTA_EVA_RPAS();
                        o_GENM_FORMATO_LISTA_EVA_RPAS.XID_FORMATO_LISTA = CShrapEncryption.EncryptString(dr["ID_FORMATO_LISTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_FORMATO_LISTA_EVA_RPAS.CODIGO = DataUtil.NullString(dr["CODIGO"]);
                        o_GENM_FORMATO_LISTA_EVA_RPAS.NTC = DataUtil.NullString(dr["NTC"]);
                        o_GENM_FORMATO_LISTA_EVA_RPAS.FEC_APRUEBA = DataUtil.ObjectToDateTime(dr["FEC_APRUEBA"]);
                        o_GENM_FORMATO_LISTA_EVA_RPAS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_FORMATO_LISTA_EVA_RPAS.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                        o_GENM_FORMATO_LISTA_EVA_RPAS.TotalVirtual = Convert.ToInt32(cmd.Parameters["Out_Var_Total"].Value.ToString().Trim());
                        l_GENM_FORMATO_LISTA.Add(o_GENM_FORMATO_LISTA_EVA_RPAS);
                    }

                    cn.Close();
                    return l_GENM_FORMATO_LISTA;
                }
            }
        }

        public T_GENM_FORMATO_LISTA_EVA_RPAS PRD_DET_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_DET_FORMATO_LISTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_FORMATO.XID_FORMATO_LISTA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Formato", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_FORMATO_LISTA_EVA_RPAS obj_FORMATO= null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_FORMATO = new T_GENM_FORMATO_LISTA_EVA_RPAS();
                        obj_FORMATO.XID_FORMATO_LISTA = CShrapEncryption.EncryptString(dr["ID_FORMATO_LISTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_FORMATO.CODIGO = DataUtil.NullString(dr["CODIGO"]);
                        obj_FORMATO.NTC = DataUtil.NullString(dr["NTC"]);
                        obj_FORMATO.FEC_APRUEBA = DataUtil.ObjectToDateTime(dr["FEC_APRUEBA"]);
                        obj_FORMATO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_FORMATO.FLG_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ACTIVO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_FORMATO;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_INSERTA_FORMATO_LISTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FORMATO.CODIGO.ToUpper();
                    cmd.Parameters.Add("In_Ntc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FORMATO.NTC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Aprueba", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FORMATO.FEC_APRUEBA;
                    cmd.Parameters.Add("In_Flg_Copia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FORMATO.FLG_COPIA_FORMATO).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FORMATO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FORMATO.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FORMATO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FORMATO.FEC_REG;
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

        public Dictionary<string, object> PRD_ACTUALIZA_FORMATO_LISTA(T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_ACTUALIZA_FORMATO_LISTA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_FORMATO.XID_FORMATO_LISTA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FORMATO.CODIGO.ToUpper();
                    cmd.Parameters.Add("In_Ntc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_FORMATO.NTC.ToUpper();
                    cmd.Parameters.Add("In_Fec_Aprueba", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FORMATO.FEC_APRUEBA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FORMATO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Activo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_FORMATO.FLG_ACTIVO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_FORMATO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_FORMATO.FEC_ACT;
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
