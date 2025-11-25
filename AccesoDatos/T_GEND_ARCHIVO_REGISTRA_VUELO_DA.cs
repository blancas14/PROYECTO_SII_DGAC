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
    public class T_GEND_ARCHIVO_REGISTRA_VUELO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_ARCHIVO_REGISTRA_VUELO> prd_sel_files_registra_vuelo(string objArchivoRegistraVuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_files_registra_vuelo", cn))
                {

                    string XREGISTRADOR_VUELO = objArchivoRegistraVuelo.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objArchivoRegistraVuelo.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Registrador_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XREGISTRADOR_VUELO);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_REGISTRA_VUELO> l_GEND_ARCHIVO_REGISTRA_VUELO = new List<T_GEND_ARCHIVO_REGISTRA_VUELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_REGISTRA_VUELO o_TGEND_ARCHIVO_REGISTRA_VUELO = new T_GEND_ARCHIVO_REGISTRA_VUELO();

                        o_TGEND_ARCHIVO_REGISTRA_VUELO.XID_ARCHIVO_REGISTRA_VUELO = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_REGISTRA_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_ARCHIVO_REGISTRA_VUELO.XID_REGISTRADOR_VUELO = CShrapEncryption.EncryptString(dr["ID_REGISTRADOR_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGEND_ARCHIVO_REGISTRA_VUELO.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_TGEND_ARCHIVO_REGISTRA_VUELO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();

                        l_GEND_ARCHIVO_REGISTRA_VUELO.Add(o_TGEND_ARCHIVO_REGISTRA_VUELO);
                    }



                    cn.Close();
                    return l_GEND_ARCHIVO_REGISTRA_VUELO;
                }
            }
        }

        public Dictionary<string, object> prd_insert_file_reg_vuelo(T_GEND_ARCHIVO_REGISTRA_VUELO o_T_Gend_Archivo_Registra_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_insert_file_reg_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Registrador_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Registra_Vuelo.XID_REGISTRADOR_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Registra_Vuelo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.FEC_REG;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Archivo_Registra_Vuelo", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("IdArchivo", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_file_reg_vuelo(T_GEND_ARCHIVO_REGISTRA_VUELO o_T_Gend_Archivo_Registra_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_file_reg_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Registra_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Registra_Vuelo.XID_ARCHIVO_REGISTRA_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.DESCRIPCION.ToUpper().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Registra_Vuelo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Registra_Vuelo.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("IdArchivo", CShrapEncryption.DecryptString(o_T_Gend_Archivo_Registra_Vuelo.XID_ARCHIVO_REGISTRA_VUELO, VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_del_file_reg_vuelo(string Id_Archivo_Registra_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_del_file_reg_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Archivo_Registra_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo_Registra_Vuelo.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("ruta", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GEND_ARCHIVO_REGISTRA_VUELO prd_det_archivo_reg_vuelo(string Id_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_det_archivo_reg_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Registra_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_REGISTRA_VUELO obj_T_Gend_Archivo_Registra_Vuelo = new T_GEND_ARCHIVO_REGISTRA_VUELO();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        obj_T_Gend_Archivo_Registra_Vuelo.XID_ARCHIVO_REGISTRA_VUELO = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_REGISTRA_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Registra_Vuelo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Registra_Vuelo.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_Gend_Archivo_Registra_Vuelo;
                }
            }
        }

    }
}
