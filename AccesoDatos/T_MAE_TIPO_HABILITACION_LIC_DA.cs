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
    public class T_MAE_TIPO_HABILITACION_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite Listar el tipo de Habilitacion para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_pag_tipo_habilitacion(string descripcion_esp, string descripcion_ing, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_habilitacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_esp.Equals(string.Empty) == true ? "0" : descripcion_esp.ToUpper();
                    cmd.Parameters.Add("In_Filtro_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion_ing.Equals(string.Empty) == true ? "0" : descripcion_ing.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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
                        o_TMAE_TIPO_HABILITACION_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_TIPO_HABILITACION_LIC.Add(o_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;
                }
            }
        }
        
        /*Permite insertar el tipo de habilitacion(Licencias)*/
        public Dictionary<string, object> prd_inserta_Tipo_Habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tipo_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION_LIC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Habilitacion", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("id_habilitacion", CShrapEncryption.EncryptString(cmd.Parameters[9].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        /*Permite obtener los datos Tipo de habilitacion por el identificador propio del Tipo de Habilitacion*/
        public T_MAE_TIPO_HABILITACION_LIC prd_det_tipo_habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tipo_habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_HABILITACION_LIC obj_TMAE_TIPO_HABILITACION_LIC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                        obj_TMAE_TIPO_HABILITACION_LIC.ID_TIPO_HABILITACION_LIC = 0;
                        obj_TMAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim();
                        obj_TMAE_TIPO_HABILITACION_LIC.DESCRIPCION_INGLES = dr["DESCRIPCION_INGLES"].ToString().Trim();
                        obj_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_HABILITACION_LIC;

                }
            }
        }

        public string prd_select_gend_tip_hab_eva(string Id_habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_gend_tip_hab_eva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_habilitacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_tip_hab_eva", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        /*Permite actualizar el Tipo habilitación*/
        public Dictionary<string, object> prd_actual_tipo_Habilitacion(T_MAE_TIPO_HABILITACION_LIC o_TMAE_TIPO_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_act_Tipo_Habilitacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_HABILITACION.XID_TIPO_HABILITACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion_esp", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.DESCRIPCION_ESPANOL.ToUpper();
                    cmd.Parameters.Add("In_Descripcion_ing", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.DESCRIPCION_INGLES.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_HABILITACION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_HABILITACION.FEC_ACT;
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
        /*Permite listar los Tipo habilitación para el Multiselect o Combobox*/
        public List<T_MAE_TIPO_HABILITACION_LIC>      prd_sel_tipo_habilitacion_Licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tipo_habilitacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        o_TMAE_TIPO_HABILITACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_HABILITACION_LIC.Add(o_TMAE_TIPO_HABILITACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;
                }
            }
        }

        public List<T_MAE_TIPO_HABILITACION_LIC> prd_sel_todos_tipo_habilitacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_select_todas_habilitac", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    l_MAE_TIPO_HABILITACION_LIC.Add(
                            new T_MAE_TIPO_HABILITACION_LIC()
                            {
                                XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey),
                                DESCRIPCION_ESPANOL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_MAE_TIPO_HABILITACION_LIC.Add(
                            new T_MAE_TIPO_HABILITACION_LIC()
                            {
                                XID_TIPO_HABILITACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_HABILITACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey),
                                DESCRIPCION_ESPANOL = dr["DESCRIPCION_ESPANOL"].ToString().Trim()
                            }
                        );
                    }
                    
                    cn.Close();
                    return l_MAE_TIPO_HABILITACION_LIC;
                }
            }
        }

    }
}
