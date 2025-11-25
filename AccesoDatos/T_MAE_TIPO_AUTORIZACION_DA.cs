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
    public class T_MAE_TIPO_AUTORIZACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        
        public List<T_MAE_TIPO_AUTORIZACION> prd_select_autorizacion_origen()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_Autorizacion_Origen", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Autorizacion_Origen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AUTORIZACION> l_T_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AUTORIZACION o_T_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION();
                        o_T_MAE_TIPO_AUTORIZACION.ID_TIPO_AUTORIZACION = Convert.ToInt32(dr["ID_TIPO_AUTORIZACION"]);
                        o_T_MAE_TIPO_AUTORIZACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AUTORIZACION.XTIPO_AUTORIZACION_ORIGEN = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_TIPO_AUTORIZACION.Add(o_T_MAE_TIPO_AUTORIZACION);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_AUTORIZACION;
                }
            }
        }

        public List<T_MAE_TIPO_AUTORIZACION> prd_select_autorizacion(string Autorizacion_Origen)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_Autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    if (Autorizacion_Origen.Equals("0"))
                    {
                        cmd.Parameters.Add("In_Id_Autorizacion_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = Autorizacion_Origen;

                    }  else {
                        cmd.Parameters.Add("In_Id_Autorizacion_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Autorizacion_Origen, VariablesWeb.AuthKey);
                    }
                    cmd.Parameters.Add("Out_Cur_Autorizacion_Origen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AUTORIZACION> l_T_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AUTORIZACION o_T_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION();
                        o_T_MAE_TIPO_AUTORIZACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_AUTORIZACION.XTIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_TIPO_AUTORIZACION.Add(o_T_MAE_TIPO_AUTORIZACION);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_AUTORIZACION;
                }
            }
        }

        public List<T_MAE_TIPO_AUTORIZACION> prd_pagina_tipo_autorizacion(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_tipo_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Tipo_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_AUTORIZACION> TipoAutorizaciones = new List<T_MAE_TIPO_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION();
                        o_TipoAutorizacion.ID_TIPO_AUTORIZACION = Convert.ToInt32(dr["ID_TIPO_AUTORIZACION"]);
                        o_TipoAutorizacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoAutorizacion.ID_AUTORIZACION_ORIGEN = dr["ID_AUTORIZACION_ORIGEN"].ToString();
                        o_TipoAutorizacion.DESCRIPCION_ORIGEN = dr["DESCRIPCION_ORIGEN"].ToString();
                        o_TipoAutorizacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        TipoAutorizaciones.Add(o_TipoAutorizacion);
                    }

                    cn.Close();
                    return TipoAutorizaciones;
                }
            }
        }

        public T_MAE_TIPO_AUTORIZACION prd_get_tipo_autorizacion(int ID_TIPO_AUTORIZACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_tipo_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AUTORIZACION;
                    cmd.Parameters.Add("Out_Cur_Tipo_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TipoAutorizacion = new T_MAE_TIPO_AUTORIZACION();
                        o_TipoAutorizacion.ID_TIPO_AUTORIZACION = Convert.ToInt32(dr["ID_TIPO_AUTORIZACION"]);
                        o_TipoAutorizacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoAutorizacion.ID_AUTORIZACION_ORIGEN = dr["ID_AUTORIZACION_ORIGEN"].ToString();
                        o_TipoAutorizacion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_TipoAutorizacion.FLG_AUTORIZACION_ORIGEN = o_TipoAutorizacion.ID_AUTORIZACION_ORIGEN == "0" ? true : false;
                        o_TipoAutorizacion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_TipoAutorizacion;
                }
            }
        }

        public Dictionary<string, object> prd_create_tipo_autorizacion(T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_tipo_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoAutorizacion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Autorizacion_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoAutorizacion.ID_AUTORIZACION_ORIGEN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoAutorizacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TipoAutorizacion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Tipo_Autorizacion", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Id_Tipo_Autorizacion", CShrapEncryption.EncryptString(cmd.Parameters[6].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_tipo_autorizacion(T_MAE_TIPO_AUTORIZACION o_TipoAutorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_tipo_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoAutorizacion.ID_TIPO_AUTORIZACION;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoAutorizacion.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Autorizacion_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TipoAutorizacion.ID_AUTORIZACION_ORIGEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TipoAutorizacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TipoAutorizacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TipoAutorizacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_inserta_gend_tip_auto_tip_act(T_GEND_TIP_AUTO_TIP_ACTIV o_TGEND_TIP_AUTO_TIP_ACTIV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_insrt_gend_tip_auto_activi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_tip_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_AUTO_TIP_ACTIV.XID_TIPO_AUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tip_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_TIP_AUTO_TIP_ACTIV.XID_TIPO_ACTIVIDAD_AUTORIZAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_TIP_AUTO_TIP_ACTIV.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_AUTO_TIP_ACTIV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_TIP_AUTO_TIP_ACTIV.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_AUTO_TIP_ACTIV.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_TIP_AUTO_TIP_ACTIV.FEC_ACT;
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

        public string prd_select_gend_tip_auto_act(string Id_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_gend_tip_auto_act", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Autorizacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_tip_auto_act", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public List<T_MAE_TIPO_AUTORIZACION> Prd_Select_Tipo_Autorizacion(string objOption)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_MAESTROS.PRD_SEL_TIPO_AUTORIZACION", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    int _ambito = 0;
                    if (DataUtil.NullString(objOption.Trim()).Length > 0)
                        _ambito = Convert.ToInt32(CShrapEncryption.DecryptString(objOption.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = _ambito;               
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_MAE_TIPO_AUTORIZACION> l_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_AUTORIZACION o_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION();
                        o_MAE_TIPO_AUTORIZACION.XTIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_TIPO_AUTORIZACION.ID_TIPO_AUTORIZACION = Convert.ToInt32(dr["ID_TIPO_AUTORIZACION"].ToString().Trim());
                        o_MAE_TIPO_AUTORIZACION.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_TIPO_AUTORIZACION.Add(o_MAE_TIPO_AUTORIZACION);
                    }

                    cn.Close();
                    return l_MAE_TIPO_AUTORIZACION;
                }
            }
        }
    }
}
