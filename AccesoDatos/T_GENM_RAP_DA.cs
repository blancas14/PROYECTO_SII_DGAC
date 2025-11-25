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
    public class T_GENM_RAP_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_RAP> prd_select_rap(string Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP> l_T_GENM_RAP = new List<T_GENM_RAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP o_T_GENM_RAP = new T_GENM_RAP();
                        o_T_GENM_RAP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_RAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_RAP.Add(o_T_GENM_RAP);
                    }

                    cn.Close();
                    return l_T_GENM_RAP;
                }
            }
        }

        public List<T_GENM_RAP> prd_select_all_rap_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_all_rap_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_All_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP> l_T_GENM_RAP = new List<T_GENM_RAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP o_T_GENM_RAP = new T_GENM_RAP();
                        o_T_GENM_RAP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_RAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_GENM_RAP.Add(o_T_GENM_RAP);
                    }

                    cn.Close();
                    return l_T_GENM_RAP;
                }
            }
        }

        public List<T_GENM_RAP> prd_pagina_rap(string DESCRIPCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_pagina_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP> Raps = new List<T_GENM_RAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP o_Rap = new T_GENM_RAP();
                        o_Rap.ID_RAP = Convert.ToInt32(dr["ID_RAP"]);
                        o_Rap.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Rap.DESCRIPCION_DETALLADA = dr["DESCRIPCION_DETALLADA"].ToString();
                        o_Rap.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Raps.Add(o_Rap);
                    }

                    cn.Close();
                    return Raps;
                }
            }
        }

        public T_GENM_RAP prd_get_rap(int ID_RAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Int32, ParameterDirection.Input).Value = ID_RAP;
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RAP o_Rap = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Rap = new T_GENM_RAP();
                        o_Rap.ID_RAP = Convert.ToInt32(dr["ID_RAP"]);
                        o_Rap.DESCRIPCION_DETALLADA = dr["DESCRIPCION_DETALLADA"].ToString();
                        o_Rap.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Rap.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }
                    return o_Rap;
                }
            }
        }

        public Dictionary<string, object> prd_create_rap(T_GENM_RAP o_Rap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Detallada", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap.DESCRIPCION_DETALLADA.Trim().ToString();
                    cmd.Parameters.Add("In_Id_Giros", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Rap.ID_GIROS.ToArray());
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rap.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rap.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_rap(T_GENM_RAP o_Rap)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_update_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rap.ID_RAP;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap.DESCRIPCION.Trim().ToUpper();
                    cmd.Parameters.Add("In_Descripcion_Detallada", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rap.DESCRIPCION_DETALLADA.Trim().ToString();
                    cmd.Parameters.Add("In_Id_Giros", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", o_Rap.ID_GIROS.ToArray());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rap.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rap.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Rap.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public List<int> prd_select_giro_x_rap(int ID_RAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_giro_x_rap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_RAP;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> ID_GIROS = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Giro.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        ID_GIROS.Add(o_Giro.ID_GIRO);
                    }

                    cn.Close();
                    return ID_GIROS;
                }
            }
        }

        public List<T_GENM_RAP> prd_sel_gir_rap_cert(string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_CERTIFICACIONES.prd_sel_gir_rap_cert", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("Out_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP> l_T_GENM_RAP = new List<T_GENM_RAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP o_T_GENM_RAP = new T_GENM_RAP();
                        o_T_GENM_RAP.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_GENM_RAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RAP.ID_RAP = Convert.ToInt32(dr["ID_RAP"]);
                        l_T_GENM_RAP.Add(o_T_GENM_RAP);
                    }

                    cn.Close();
                    return l_T_GENM_RAP;
                }
            }
        }

        public List<T_GENM_RAP> PRD_RAP_AERONAVE_PA(string In_Id_Anio, string In_Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.PRD_RAP_AERONAVE_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(In_Id_Anio);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(In_Id_Mes);
                    cmd.Parameters.Add("Out_Cur_Rap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RAP> l_T_GENM_RAP = new List<T_GENM_RAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RAP o_T_GENM_RAP = new T_GENM_RAP();
                        o_T_GENM_RAP.DESCRIPCION = dr["RAP"].ToString().Trim();
                        //o_T_GENM_RAP.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RAP.XRAP = DataUtil.ObjectToInt32(dr["ID_RAP"]).ToString();
                        l_T_GENM_RAP.Add(o_T_GENM_RAP);
                    }

                    cn.Close();
                    return l_T_GENM_RAP;
                }
            }
        }

    }
}
