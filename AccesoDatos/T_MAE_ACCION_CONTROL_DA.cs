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
    public class T_MAE_ACCION_CONTROL_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_MAE_ACCION_CONTROL_DGAC prd_det_accion_control(string xid_unidad_organica, string xid_unidad_accion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_accion_control", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Unidad_Organica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_unidad_organica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Unidad_Accion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_unidad_accion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Accion_control", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ACCION_CONTROL_DGAC obj_TMAE_ACCION_CONTROL_DGAC = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC();
                        obj_TMAE_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_ACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ACCION_CONTROL_DGAC.XID_UNIDAD_ORGANICA = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ORGANICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ACCION_CONTROL_DGAC.XID_UNIDAD_ACCION = CShrapEncryption.EncryptString(dr["ID_UNIDAD_ACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ACCION_CONTROL_DGAC.RUTA = dr["RUTA"].ToString().Trim();
                        obj_TMAE_ACCION_CONTROL_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ACCION_CONTROL_DGAC.VIEW_RUTA = dr["VIEW_RUTA"].ToString().Trim();

                    }

                    cn.Close();
                    return obj_TMAE_ACCION_CONTROL_DGAC;

                }
            }
        }

        public List<T_MAE_ACCION_CONTROL_DGAC> Prd_sel_pag_AccionControlDGAC(string objDescripcion, int page, int pageSize)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.Prd_sel_pag_AccionControlDGAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("objDescripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = objDescripcion.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Disposicion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ACCION_CONTROL_DGAC> l_MAE_ACCION_CONTROL_DGAC = new List<T_MAE_ACCION_CONTROL_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ACCION_CONTROL_DGAC o_T_MAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC();
                        o_T_MAE_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_ACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_MAE_ACCION_CONTROL_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ACCION_CONTROL_DGAC.COLOR = dr["COLOR"].ToString().Trim();
                        o_T_MAE_ACCION_CONTROL_DGAC.FLG_NOTIFICACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NOTIFICACION"].ToString().Trim()));
                        o_T_MAE_ACCION_CONTROL_DGAC.CANT_DIAS_VENC_NOTIF = dr["CANT_DIAS_VENC_NOTIF"].ToString().Trim();
                        o_T_MAE_ACCION_CONTROL_DGAC.FLG_CALENDARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALENDARIO"].ToString().Trim()));
                        o_T_MAE_ACCION_CONTROL_DGAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                        o_T_MAE_ACCION_CONTROL_DGAC.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_MAE_ACCION_CONTROL_DGAC.Add(o_T_MAE_ACCION_CONTROL_DGAC);
                    }

                    cn.Close();
                    return l_MAE_ACCION_CONTROL_DGAC;
                }
            }
        }

        public T_MAE_ACCION_CONTROL_DGAC prd_det_AlertasJIAC(T_MAE_ACCION_CONTROL_DGAC o_MAE_COLOR_OJO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_det_accion_controlS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_AccionControl", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_COLOR_OJO.XID_ACCION_CONTROL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Accion_control", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ACCION_CONTROL_DGAC obj_TMAE_ACCION_CONTROL_DGAC = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC();
                        obj_TMAE_ACCION_CONTROL_DGAC.XID_ACCION_CONTROL = CShrapEncryption.EncryptString(dr["ID_ACCION_CONTROL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_ACCION_CONTROL_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_ACCION_CONTROL_DGAC.COLOR = dr["COLOR"].ToString().Trim();
                        obj_TMAE_ACCION_CONTROL_DGAC.FLG_NOTIFICACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_NOTIFICACION"].ToString().Trim()));
                        obj_TMAE_ACCION_CONTROL_DGAC.CANT_DIAS_VENC_NOTIF = dr["CANT_DIAS_VENC_NOTIF"].ToString().Trim();
                        obj_TMAE_ACCION_CONTROL_DGAC.FLG_CALENDARIO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CALENDARIO"].ToString().Trim()));
                        obj_TMAE_ACCION_CONTROL_DGAC.FLG_CORREO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CORREO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_ACCION_CONTROL_DGAC;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Disposicion(T_MAE_ACCION_CONTROL_DGAC objAccionControl)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_actualiza_Disposicion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DisposicionAccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objAccionControl.XID_ACCION_CONTROL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Color", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAccionControl.COLOR==null?"":objAccionControl.COLOR.ToString().Trim();
                    cmd.Parameters.Add("In_Flg_Notificacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objAccionControl.FLG_NOTIFICACION).ToString();
                    cmd.Parameters.Add("In_CantDiasVenc", OracleDbType.Varchar2, ParameterDirection.Input).Value = objAccionControl.CANT_DIAS_VENC_NOTIF==null?"":objAccionControl.CANT_DIAS_VENC_NOTIF;
                    cmd.Parameters.Add("In_Flg_Calendario", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objAccionControl.FLG_CALENDARIO).ToString();
                    cmd.Parameters.Add("In_Flg_Correo", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objAccionControl.FLG_CORREO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objAccionControl.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objAccionControl.FEC_ACT;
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


    }
}
