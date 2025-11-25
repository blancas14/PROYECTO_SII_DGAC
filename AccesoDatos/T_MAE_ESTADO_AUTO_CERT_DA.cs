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
    public class T_MAE_ESTADO_AUTO_CERT_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_ESTADO_AUTO_CERT> prd_select_estado_autorizacion(string tipo)
        {
            string nombre_procedimiento = "";
            string cursor = "";
            if (tipo.Equals("AUTORIZACION")){
                nombre_procedimiento = "PCK_EMPRESAS.prd_select_Estado_Autorizacion";
                cursor = "Out_Cur_Estado_Autorizacion";
            }
            else{
                nombre_procedimiento = "PCK_EMPRESAS.prd_select_Est_Certificacion";
                cursor = "Out_Cur_Estado_Certificacion";
            }

            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand(nombre_procedimiento, cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(cursor, OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_AUTO_CERT> l_T_MAE_ESTADO_AUTO_CERT = new List<T_MAE_ESTADO_AUTO_CERT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_AUTO_CERT o_T_MAE_ESTADO_AUTO_CERT = new T_MAE_ESTADO_AUTO_CERT();
                        o_T_MAE_ESTADO_AUTO_CERT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_ESTADO_AUTO_CERT.XESTADO_AUTO_CERT = CShrapEncryption.EncryptString(dr["ID_ESTADO_AUTO_CERT"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_ESTADO_AUTO_CERT.Add(o_T_MAE_ESTADO_AUTO_CERT);
                    }

                    cn.Close();
                    return l_T_MAE_ESTADO_AUTO_CERT;
                }
            }
        }

        public List<T_MAE_ESTADO_AUTO_CERT> prd_pagina_estado_auto_cert(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_estado_auto_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Estado_Auto_Cert", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTADO_AUTO_CERT> EstadosAutoCert = new List<T_MAE_ESTADO_AUTO_CERT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTADO_AUTO_CERT o_EstadoAutoCert = new T_MAE_ESTADO_AUTO_CERT();
                        o_EstadoAutoCert.ID_ESTADO_AUTO_CERT = Convert.ToInt32(dr["ID_ESTADO_AUTO_CERT"]);
                        o_EstadoAutoCert.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_EstadoAutoCert.FLG_CERTIFICACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CERTIFICACION"]));
                        o_EstadoAutoCert.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        EstadosAutoCert.Add(o_EstadoAutoCert);
                    }

                    cn.Close();
                    return EstadosAutoCert;
                }
            }
        }

        public T_MAE_ESTADO_AUTO_CERT prd_get_estado_auto_cert(int ID_TIPO_AUTORIZACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_estado_auto_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Auto_Cert", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_AUTORIZACION;
                    cmd.Parameters.Add("Out_Cur_Estado_Auto_Cert", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_ESTADO_AUTO_CERT o_Estado_Auto_Cert = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Estado_Auto_Cert = new T_MAE_ESTADO_AUTO_CERT();
                        o_Estado_Auto_Cert.ID_ESTADO_AUTO_CERT = Convert.ToInt32(dr["ID_ESTADO_AUTO_CERT"]);
                        o_Estado_Auto_Cert.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Estado_Auto_Cert.FLG_CERTIFICACION = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CERTIFICACION"]));
                        o_Estado_Auto_Cert.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Estado_Auto_Cert;
                }
            }
        }

        public Dictionary<string, object> prd_create_estado_auto_cert(T_MAE_ESTADO_AUTO_CERT o_EstadoAutoCert)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_estado_auto_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_EstadoAutoCert.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Certificacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_EstadoAutoCert.FLG_CERTIFICACION).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_EstadoAutoCert.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_EstadoAutoCert.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_estado_auto_cert(T_MAE_ESTADO_AUTO_CERT o_EstadoAutoCert)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_estado_auto_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Auto_Cert", OracleDbType.Int32, ParameterDirection.Input).Value = o_EstadoAutoCert.ID_ESTADO_AUTO_CERT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_EstadoAutoCert.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Flg_Certificacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_EstadoAutoCert.FLG_CERTIFICACION).ToString();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_EstadoAutoCert.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_EstadoAutoCert.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_EstadoAutoCert.FEC_ACT;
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

    }
}
