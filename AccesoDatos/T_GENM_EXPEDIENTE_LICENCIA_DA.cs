using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_GENM_EXPEDIENTE_LICENCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_expediente(T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_expediente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Legajo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.NRO_LEGAJO;
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_LICENCIA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.RUTA;
                    cmd.Parameters.Add("In_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.NOMBRE_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Tipo_Expediente_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_TIPO_EXPEDIENTE_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EXPEDIENTE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Expediente", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Expediente", CShrapEncryption.EncryptString(cmd.Parameters[11].Value.ToString().Trim(), VariablesWeb.AuthKey));
                    return result;

                }
            }
        }

        public List<T_MAE_TIPO_EXPEDIENTE_LIC> prd_select_expediente_licencia(string Id_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_expediente_licencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Expediente_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EXPEDIENTE_LIC> l_MAE_EXPEDIENTE = new List<T_MAE_TIPO_EXPEDIENTE_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EXPEDIENTE_LIC o_T_MAE_EXPEDIENTE = new T_MAE_TIPO_EXPEDIENTE_LIC();
                        o_T_MAE_EXPEDIENTE.XID_TIPO_EXPEDIENTE_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EXPEDIENTE_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_EXPEDIENTE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_EXPEDIENTE.Add(o_T_MAE_EXPEDIENTE);
                    }

                    cn.Close();
                    return l_MAE_EXPEDIENTE;
                }
            }
        }

        public List<T_GENM_EXPEDIENTE_LICENCIA> prd_sel_pag_Expediente(string Id_Licencia, string Id_Tipo_Expediente, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_Expediente", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Expediente", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Tipo_Expediente, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Expediente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXPEDIENTE_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_GENM_EXPEDIENTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA();
                        o_TGENM_EXPEDIENTE_LICENCIA.XID_EXPEDIENTE_LICENCIA = CShrapEncryption.EncryptString(dr["ID_EXPEDIENTE_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_EXPEDIENTE_LICENCIA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_EXPEDIENTE_LICENCIA.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString().Trim();
                        o_TGENM_EXPEDIENTE_LICENCIA.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        //o_TGENM_EXPEDIENTE_LICENCIA.RUTA = dr["RUTA"].ToString().Trim();
                        o_TGENM_EXPEDIENTE_LICENCIA.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        o_TGENM_EXPEDIENTE_LICENCIA.XID_TIPO_EXPEDIENTE_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EXPEDIENTE_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_EXPEDIENTE_LICENCIA.TIPO_EXPEDIENTE = dr["TIPO_EXPEDIENTE"].ToString().Trim();
                        o_TGENM_EXPEDIENTE_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_EXPEDIENTE_LICENCIA.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_TGENM_EXPEDIENTE_LICENCIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_TIPO_LICENCIA.Add(o_TGENM_EXPEDIENTE_LICENCIA);
                    }
                    
                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }

        public T_GENM_EXPEDIENTE_LICENCIA prd_detalle_Expediente(string XID_EXPEDIENTE_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_det_Expediente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Expediente", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EXPEDIENTE_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Expediente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_EXPEDIENTE_LICENCIA o_T_Genm_Expediente_Licencia = new T_GENM_EXPEDIENTE_LICENCIA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Expediente_Licencia.XID_EXPEDIENTE_LICENCIA = CShrapEncryption.EncryptString(dr["ID_EXPEDIENTE_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Expediente_Licencia.NRO_LEGAJO = dr["NRO_LEGAJO"].ToString().Trim();
                        //o_T_Genm_Expediente_Licencia.RUTA = dr["RUTA"].ToString().Trim();
                        o_T_Genm_Expediente_Licencia.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                       
                    }

                    cn.Close();
                    return o_T_Genm_Expediente_Licencia;
                }
            }
        }

        public Dictionary<string, object> prd_Eliminar_Expediente(T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_Eliminar_Expediente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Expediente", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_EXPEDIENTE_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_USUARIO> prd_select_usuario_expediente()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_Expediente_Usuario", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> l_MAE_USUARIO = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_TGENM_USUARIO = new T_GENM_USUARIO();
                        o_TGENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_USUARIO.LOGIN = dr["LOGIN"].ToString().Trim();
                        l_MAE_USUARIO.Add(o_TGENM_USUARIO);
                    }

                    cn.Close();
                    return l_MAE_USUARIO;
                }
            }
        }

        public List<T_GENM_EXPEDIENTE_LICENCIA> prd_Lista_Documentos_Migracion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_Documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EXPEDIENTE_LICENCIA> Lista_Documentos = new List<T_GENM_EXPEDIENTE_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_EXPEDIENTE_LICENCIA Documento = new T_GENM_EXPEDIENTE_LICENCIA();

                        Documento.NOMBRE_ARCHIVO = dr["NOMBRE_ARCHIVO"].ToString().Trim();
                        Documento.OLD_NOMBRE_ARCHIVO = dr["OLD_NOMBRE_ARCHIVO"].ToString().Trim();
                        Lista_Documentos.Add(Documento);
                    }

                    cn.Close();
                    return Lista_Documentos;
                }
            }
        }

    }
}
