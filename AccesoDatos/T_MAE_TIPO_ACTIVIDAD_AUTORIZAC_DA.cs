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
    public class T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite paginar los registros del color de cabello*/

        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_sel_pag_tipo_actividad(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_tipo_actividad", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_tipo_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> l_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_T_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                        o_T_MAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_ACTIVIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_ACTIVIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_TIPO_ACTIVIDAD.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_TIPO_ACTIVIDAD.Add(o_T_MAE_TIPO_ACTIVIDAD);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ACTIVIDAD;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_TMAE_TIPO_ACTIVIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_tipo_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_ACTIVIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.FEC_ACT;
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

        public T_MAE_TIPO_ACTIVIDAD_AUTORIZAC prd_det_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_MAE_TIPO_ACTIVIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_det_tipo_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_tipo_actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_tipo_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_ACTIVIDAD_AUTORIZAC obj_TMAE_TIPO_ACTIVIDAD = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                        obj_TMAE_TIPO_ACTIVIDAD.ID_TIPO_ACTIVIDAD_AUTORIZAC = 0;
                        obj_TMAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_TIPO_ACTIVIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_TIPO_ACTIVIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_TIPO_ACTIVIDAD;

                }
            }
        }

        public Dictionary<string, object> prd_act_tipo_actividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_TMAE_TIPO_ACTIVIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_act_tipo_actividad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_tipo_actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_TIPO_ACTIVIDAD.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_TIPO_ACTIVIDAD.FEC_ACT;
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

        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_select_tipo_actividad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_tipo_actividad", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_tipo_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> l_MAE_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_T_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                        o_T_MAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_TIPO_ACTIVIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_ACTIVIDAD.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_MAE_TIPO_ACTIVIDAD.Add(o_T_MAE_TIPO_ACTIVIDAD);
                    }

                    cn.Close();
                    return l_MAE_TIPO_ACTIVIDAD;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> prd_select_Tipo_Actividad_Auto(string Tipo_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_Tipo_Actividad_Auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Tipo_Autorizacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> l_T_TIPO_ACTIVIDAD = new List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_T_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                        o_T_TIPO_ACTIVIDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_TIPO_ACTIVIDAD.Add(o_T_TIPO_ACTIVIDAD);
                    }

                    cn.Close();
                    return l_T_TIPO_ACTIVIDAD; 
                }
            }
        }

    }
}
