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
    public class T_MAE_TIPO_ARCHIVO_EXTRANET_DA : BaseConexion
    {
        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> prd_sel_tip_archivo_ext()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_sel_tip_archivo_ext", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Archivo_Ext", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_MAE_TIPO_ARCHIVO_EXTRANET = new List<T_MAE_TIPO_ARCHIVO_EXTRANET>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_EXTRANET o_TMAE_TIPOARCHIVOEXTRANET = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        o_TMAE_TIPOARCHIVOEXTRANET.XID_TIPO_ARCHIVO_EXTRANET = CShrapEncryption.EncryptString(dr["ID_TIPO_ARCHIVO_EXTRANET"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPOARCHIVOEXTRANET.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPOARCHIVOEXTRANET.ID_ARCHIVO_ORIGEN = Convert.ToInt32(dr["ID_ARCHIVO_ORIGEN"].ToString().Trim());
                        o_TMAE_TIPOARCHIVOEXTRANET.ID_TIPO_ARCHIVO_EXTRANET = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_EXTRANET"].ToString().Trim());
                        l_MAE_TIPO_ARCHIVO_EXTRANET.Add(o_TMAE_TIPOARCHIVOEXTRANET);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ARCHIVO_EXTRANET;
                }
            }

        }

        public List<T_MAE_TIPO_ARCHIVO_EXTRANET> prd_sel_pag_tipo_archivo(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_sel_pag_tipo_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_MAE_TIPO_ARCHIVO = new List<T_MAE_TIPO_ARCHIVO_EXTRANET>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_EXTRANET o_TMAE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        o_TMAE_TIPO_ARCHIVO.XID_TIPO_ARCHIVO_EXTRANET = CShrapEncryption.EncryptString(dr["ID_TIPO_ARCHIVO_EXTRANET"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_ARCHIVO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_ARCHIVO.DESC_ARCHIVO = dr["DESC_ARCHIVO"].ToString().Trim();
                        o_TMAE_TIPO_ARCHIVO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_ARCHIVO.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_ARCHIVO.Add(o_TMAE_TIPO_ARCHIVO);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ARCHIVO;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_inserta_tip_archivo_ext", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_ARCHIVO_ORIGEN;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_ARCHIVO_EXTRANET.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_update_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_update_tip_archivo_ext", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_ARCHIVO_EXTRANET.XID_TIPO_ARCHIVO_EXTRANET, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Archivo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_ARCHIVO_ORIGEN;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_MAE_TIPO_ARCHIVO_EXTRANET.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_MAE_TIPO_ARCHIVO_EXTRANET.FEC_ACT;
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

        public T_MAE_TIPO_ARCHIVO_EXTRANET prd_get_tip_archivo_ext(T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_tip_archivo_ext", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_MAE_TIPO_ARCHIVO_EXTRANET.XID_TIPO_ARCHIVO_EXTRANET.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Archivo_Ext", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_ARCHIVO_EXTRANET obj_T_MAE_TIPO_ARCHIVO_EXTRANET = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_TIPO_ARCHIVO_ORIGEN = 0;
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET.XID_TIPO_ARCHIVO_EXTRANET = CShrapEncryption.EncryptString(dr["ID_TIPO_ARCHIVO_EXTRANET"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET.ID_ARCHIVO_ORIGEN = Convert.ToInt32(dr["ID_ARCHIVO_ORIGEN"].ToString().Trim());
                        obj_T_MAE_TIPO_ARCHIVO_EXTRANET.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_MAE_TIPO_ARCHIVO_EXTRANET;

                }
            }
        }
        
    }
}
