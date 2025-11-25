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
    public class T_MAE_UNIDAD_ACCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_UNIDAD_ACCION> prd_sel_pag_Acciones(string xid_unidad,string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_sel_pag_Acciones", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(xid_unidad,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Accion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_UNIDAD_ACCION> l_MAE_UNIDAD_ACCION = new List<T_MAE_UNIDAD_ACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_UNIDAD_ACCION o_T_MAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION();
                        o_T_MAE_UNIDAD_ACCION.XID_UNIDAD_ACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_UNIDAD_ACCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_UNIDAD_ACCION.DESC_ESTADO = dr["DESC_ESTADO"].ToString().Trim();
                        o_T_MAE_UNIDAD_ACCION.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_MAE_UNIDAD_ACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_MAE_UNIDAD_ACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_MAE_UNIDAD_ACCION.Add(o_T_MAE_UNIDAD_ACCION);
                    }

                    cn.Close();
                    return l_MAE_UNIDAD_ACCION;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_Accion(T_MAE_UNIDAD_ACCION o_TMAE_UNIDAD_ACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_Accion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ACCION.XID_ESTADO_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDAD_ACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.FECH_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.FECH_ACT;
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

        public Dictionary<string, object> prd_actualiza_Accion(T_MAE_UNIDAD_ACCION o_TMAE_UNIDAD_ACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_Accion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ACCION.XID_UNIDAD_ACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_UNIDAD_ACCION.XID_ESTADO_INFRACCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_UNIDAD_ACCION.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.FECH_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_UNIDAD_ACCION.FECH_ACT;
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

        public T_MAE_UNIDAD_ACCION prd_det_unidad_accion(T_MAE_UNIDAD_ACCION o_MAE_UNIDAD_ACCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_unidad_accion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_UNIDAD_ACCION.XID_UNIDAD_ACCION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Unidad_Accion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_UNIDAD_ACCION obj_TMAE_UNIDAD_ACCION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION();
                        obj_TMAE_UNIDAD_ACCION.XID_UNIDAD_ACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDAD_ACCION.XID_ESTADO_INFRACCION = CShrapEncryption.EncryptString(dr["ID_ESTADO_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_UNIDAD_ACCION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_UNIDAD_ACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_UNIDAD_ACCION;

                }
            }
        }


    }
}
