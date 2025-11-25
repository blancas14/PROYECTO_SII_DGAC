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
    public class T_MAE_TIPO_EVALUACION_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite Listar el tipo de Evaluacion para mostrarlo en la tabla*/
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_pag_tipo_evaluaion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_sel_pag_tipo_evaluacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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
                        o_TMAE_TIPO_EVALUACION_LIC.FLG_HABILITACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HABILITACION"].ToString().Trim()));
                        o_TMAE_TIPO_EVALUACION_LIC.FLG_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_LICENCIA"].ToString().Trim()));
                        o_TMAE_TIPO_EVALUACION_LIC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }

        /*Permite insertar el tipo de evaluacion*/
        public Dictionary<string, object> prd_inserta_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_inserta_tipo_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LIC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Licencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LIC.FLG_LICENCIA).ToString();
                    cmd.Parameters.Add("In_Flg_Habilitacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LIC.FLG_HABILITACION).ToString();
                    cmd.Parameters.Add("In_Flg_Prorroga", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LIC.FLG_PRORROGA).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LIC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite listar las  por el identificador propio estado de la nacionalidad */
        public T_MAE_TIPO_EVALUACION_LIC prd_det_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_det_tipo_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_tipo_evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tipo_evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_EVALUACION_LIC obj_TMAE_TIPO_EVALUACION_LIC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC();
                        obj_TMAE_TIPO_EVALUACION_LIC.ID_TIPO_EVALUACION_LIC = 0;
                        obj_TMAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_EVALUACION_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_EVALUACION_LIC.FLG_LICENCIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_LICENCIA"].ToString().Trim()));
                        obj_TMAE_TIPO_EVALUACION_LIC.FLG_HABILITACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HABILITACION"].ToString().Trim()));
                        obj_TMAE_TIPO_EVALUACION_LIC.FLG_PRORROGA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PRORROGA"].ToString().Trim()));
                        obj_TMAE_TIPO_EVALUACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_TIPO_EVALUACION_LIC.XFLG_PRORROGA = dr["FLG_PRORROGA"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_EVALUACION_LIC;

                }
            }
        }

        /*Permite actualizar la tipo_evaluacion*/
        public Dictionary<string, object> prd_actual_tipo_evaluacion(T_MAE_TIPO_EVALUACION_LIC o_TMAE_TIPO_EVALUACION_LI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_act_tipo_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_EVALUACION_LI.XID_TIPO_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LI.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Licencia", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LI.FLG_LICENCIA).ToString();
                    cmd.Parameters.Add("In_Flg_Habilitacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LI.FLG_HABILITACION).ToString();
                    cmd.Parameters.Add("In_Flg_Prorroga", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_EVALUACION_LI.FLG_PRORROGA).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LI.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_EVALUACION_LI.FEC_ACT;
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

        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_habilitacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tip_evaluac_x_hab", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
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
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }

        /*Permite listar los Tipo de Evaluacion para el Multiselect o Combobox*/
        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_Licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA.prd_select_tipo_evaluacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }


        public List<T_MAE_TIPO_EVALUACION_LIC> prd_sel_tipo_evaluacion_Habilitacion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_detalle_Evaluacion_Hab", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Hab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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
                        l_MAE_TIPO_EVALUACION_LIC.Add(o_TMAE_TIPO_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_MAE_TIPO_EVALUACION_LIC;
                }
            }
        }

       

    }
}
