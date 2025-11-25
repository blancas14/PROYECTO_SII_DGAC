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
    public class T_MAE_TIPO_LICENCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite Listar el tipo de Licencia para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_LICENCIA> prd_sel_pag_tipo_licencia(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_licencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_esp.Equals(string.Empty) == true ? "0" : descripcion_esp.ToUpper();
                    cmd.Parameters.Add("In_Filtro_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_ing.Equals(string.Empty) == true ? "0" : descripcion_ing.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        o_TMAE_TIPO_LICENCIA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_LICENCIA.DESCRIPCION_TIPO_FUNCION = dr["DESCIPCION_FUNCION"].ToString().Trim();
                        o_TMAE_TIPO_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_LICENCIA.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_TIPO_LICENCIA.Add(o_TMAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }

        /*Permite insertar el tipo de Licencias*/
        public Dictionary<string, object> prd_inserta_Tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tipo_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Id_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LICENCIA.XID_TIPO_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_LICENCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Licencia", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("Id_Licencia", CShrapEncryption.EncryptString(cmd.Parameters[10].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        /*Permite obtener los datos Tipo de Licencias por el identificador propio del Tipo de Licencias*/
        public T_MAE_TIPO_LICENCIA prd_det_tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tipo_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_LICENCIA obj_TMAE_TIPO_LICENCIA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        obj_TMAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = 0;
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(dr["ID_TIPO_FUNCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        obj_TMAE_TIPO_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_LICENCIA;

                }
            }
        }

        public string prd_select_gend_tip_lic_eva(string Id_licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_gend_tip_lic_eva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_tip_lic_eva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        //Devuelve los valores para el Multiselect de Tipo Habilitacion
        public string prd_select_gend_tip_lic_hab(string Id_licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_gend_tip_lic_hab", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_tip_lic_hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        /*Permite actualizar el Tipo Licencia*/
        public Dictionary<string, object> prd_actual_tipo_Licencia(T_MAE_TIPO_LICENCIA o_TMAE_TIPO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_act_Tipo_Licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Id_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_LICENCIA.XID_TIPO_FUNCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_LICENCIA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_LICENCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite Listar el tipo de Licencia para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_pag_tip_licen_habiltac(string Id_licencia, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tip_licen_habiltac", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tip_licen_hababil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                        o_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        o_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_HABILITACION_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_HABILITACION_LIC.Add(o_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;
                }
            }
        }

        //Devuelve los valores para el Multiselect de Tipo Habilitacion
        public string prd_select_gend_tip_lic_Rest(string Id_licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_gend_tip_lic_Rest", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_tip_lic_rest", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_pag_tip_licen_Evaluac(string Id_licencia, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tip_licen_Evaluac", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tip_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_EVALUACION_LIC> l_MAE_TIPO_EVALUACION_LIC = new List<T_MAE_TIPO_EVALUACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC();
                        o_TMAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_EVALUACION_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_TIPO_EVALUACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_EVALUACION_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }

        public List<T_MAE_TIPO_RESTRICCION> prd_sel_pag_tip_licen_restriccion(string Id_licencia, int NumPag = 1, int CantRegxPag = 5)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tip_licen_Restric", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_licencia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tip_Restriccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_RESTRICCION = new List<T_MAE_TIPO_RESTRICCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_RESTRICCION o_TMAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_RESTRICCION();
                        o_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_RESTRICCION = CShrapEncryption.EncryptString(dr["ID_TIPO_RESTRICCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        o_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_TIPO_HABILITACION_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_RESTRICCION.Add(o_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_RESTRICCION;
                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> prd_select_tipo_licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tipo_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA obj_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        obj_TMAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = 0;
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_LICENCIA.Add(obj_TMAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;

                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> Prd_Select_Tipo_Licencia_Prevalidacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PREVALIDACION.PRD_SELECT_TIPO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA obj_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        obj_TMAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = 0;
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_LICENCIA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_LICENCIA.Add(obj_TMAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> prd_ListaTipoLicenciaTOnline(string objOption)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_ListaTipoLicencia", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_TipoLicencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objOption.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_TipoLicencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }
        public List<T_MAE_TIPO_LICENCIA> prd_get_tipo_licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tipo_licencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA obj_TMAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        obj_TMAE_TIPO_LICENCIA.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_LICENCIA"]);
                        obj_TMAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        l_MAE_TIPO_LICENCIA.Add(obj_TMAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;

                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Lista_Tipo_Licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SIPA_WEB.prd_ListaTipoLicencia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TipoLicencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
                    T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = null;
                    DataSet ds = new DataSet();

                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Lista_Tipo_Licencia_WCF()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_LISTA_TIPO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_TipoLicencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
                    T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = null;
                    DataSet ds = new DataSet();

                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString();
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString();
                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> Prd_Obtener_Info_Tipo_Licencia(string Usuario_SIIDGAC, string idioma)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_GET_INFO_TIPO_LICENCIA_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Usuario_Siidgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = Usuario_SIIDGAC.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = dr["TIPO_LICENCIA_ESP"].ToString().Trim();
                        o_MAE_TIPO_LICENCIA.DESCRIPCION_INGLES = dr["TIPO_LICENCIA_ENG"].ToString().Trim();
                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    if (l_MAE_TIPO_LICENCIA.Count == 0)
                    {
                        T_MAE_TIPO_LICENCIA o_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA();
                        o_MAE_TIPO_LICENCIA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        if (idioma == "EN")
                            o_MAE_TIPO_LICENCIA.DESCRIPCION_INGLES = "The user entered in the Operator Data section does not exist, correct the name and try again.";
                        else
                            o_MAE_TIPO_LICENCIA.DESCRIPCION_ESPANOL = "El usuario ingresado en la sección Datos del Operador no existe, corrija el nombre y vuelva a intentarlo.";

                        l_MAE_TIPO_LICENCIA.Add(o_MAE_TIPO_LICENCIA);
                    }

                    cn.Close();
                    return l_MAE_TIPO_LICENCIA;
                }
            }
        }
    }
}
