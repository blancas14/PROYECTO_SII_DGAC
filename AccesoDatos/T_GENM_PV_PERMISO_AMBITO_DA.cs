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
using static Entidades.BEListaAsientos;

namespace AccesoDatos
{
    public class T_GENM_PV_PERMISO_AMBITO_DA : BaseConexion
    {
        public List<T_GENM_PV_PERMISO_AMBITO> Prd_Pagina_Permiso_Ambito(string cbxAmbito, string cbxAutorizacion,int NumPag, int CantRegxPagina)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_PAG_PERMISO_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = (cbxAmbito == null || DataUtil.NullString(cbxAmbito).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(cbxAmbito, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = (cbxAutorizacion == null || DataUtil.NullString(cbxAutorizacion).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(cbxAutorizacion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPagina;               

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PERMISO_AMBITO> l_GENM_PV_PERMISO_AMBITO = new List<T_GENM_PV_PERMISO_AMBITO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO();
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.TIPO_AMBITO = DataUtil.NullString(dr["TIPO_AMBITO"]);
                        o_GENM_PV_PERMISO_AMBITO.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.TIPO_AUTORIZACION = DataUtil.NullString(dr["TIPO_AUTORIZACION"]);
                        o_GENM_PV_PERMISO_AMBITO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PERMISO_AMBITO.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        l_GENM_PV_PERMISO_AMBITO.Add(o_GENM_PV_PERMISO_AMBITO);
                    }

                    cn.Close();
                    return l_GENM_PV_PERMISO_AMBITO;

                }
            }
        }

        public List<T_GENM_PV_PERMISO_AMBITO> Prd_Select_Permiso_Ambito(string XID_PV_TIPO_AMBITO, string Flg_Considerar_Todos = "0")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_PERMISO_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_PV_TIPO_AMBITO == null || DataUtil.NullString(XID_PV_TIPO_AMBITO).Trim().Equals(string.Empty)) ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Considerar_Todos", OracleDbType.Int32, ParameterDirection.Input).Value = Flg_Considerar_Todos.Trim();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_PERMISO_AMBITO> l_GENM_PV_PERMISO_AMBITO = new List<T_GENM_PV_PERMISO_AMBITO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO = new T_GENM_PV_PERMISO_AMBITO();
                        o_GENM_PV_PERMISO_AMBITO.ID_PV_PERMISO_AMBITO = DataUtil.ObjectToInt32(dr["ID_PV_PERMISO_AMBITO"]);
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.ID_TIPO_AUTORIZACION = DataUtil.ObjectToInt32(dr["ID_TIPO_AUTORIZACION"]);
                        o_GENM_PV_PERMISO_AMBITO.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.ID_PV_TIPO_AMBITO = DataUtil.ObjectToInt32(dr["ID_PV_TIPO_AMBITO"]);
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.DESCRIPCION_ESP = dr["DESCRIPCION_ESP"].ToString().Trim();
                        o_GENM_PV_PERMISO_AMBITO.DESCRIPCION_ENG = dr["DESCRIPCION_ENG"].ToString().Trim();
                        l_GENM_PV_PERMISO_AMBITO.Add(o_GENM_PV_PERMISO_AMBITO);
                    }

                    cn.Close();
                    return l_GENM_PV_PERMISO_AMBITO;
                }
            }
        }

        public T_GENM_PV_PERMISO_AMBITO Prd_Detalle_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_DET_PERMISO_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO.Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_PERMISO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.XID_PV_TIPO_AMBITO = CShrapEncryption.EncryptString(dr["ID_PV_TIPO_AMBITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.TIPO_AMBITO = dr["TIPO_AMBITO"].ToString().Trim();
                        o_GENM_PV_PERMISO_AMBITO.XID_TIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PV_PERMISO_AMBITO.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString().Trim();
                        o_GENM_PV_PERMISO_AMBITO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GENM_PV_PERMISO_AMBITO.ESTADO = dr["ESTADO"].ToString().Trim();
                    }

                    cn.Close();
                    return o_GENM_PV_PERMISO_AMBITO;
                }
            }
        }

        public Dictionary<string, object> Prd_Inserta_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_INSERT_PERMISO_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_PERMISO_AMBITO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PERMISO_AMBITO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PERMISO_AMBITO.FEC_REG;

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

        public Dictionary<string, object> Prd_Actualiza_Permiso_Ambito(T_GENM_PV_PERMISO_AMBITO o_GENM_PV_PERMISO_AMBITO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_UPDATE_PERMISO_AMBITO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_PV_PERMISO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_PV_PERMISO_AMBITO.XID_TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_PV_PERMISO_AMBITO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_PV_PERMISO_AMBITO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_PV_PERMISO_AMBITO.FEC_ACT;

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
