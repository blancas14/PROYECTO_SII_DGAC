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
    public class T_GENM_DIRECCION_MTC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar la dirección MTC*/
        public List<T_GENM_DIRECCION_MTC> prd_pagina_direccion_mtc(string Filtro, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_pagina_direccion_mtc",cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DIRECCIONMTC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_DIRECCIONMTC.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_GENM_DIRECCION_MTC.Add(o_TGENM_DIRECCIONMTC);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION_MTC;
                }
            }
        }
        /*Permite listar la dirección MTC*/
        public List<T_GENM_DIRECCION_MTC> prd_select_direccion_mtc()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCIONMTC.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"]);
                        o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_DIRECCION_MTC.Add(o_TGENM_DIRECCIONMTC);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION_MTC;
                }
            }
        }
        /*Permite listar la dirección MTC por el identificador de la dirección MTC*/
        public T_GENM_DIRECCION_MTC prd_detalle_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DIRECCIONMTC.XDIRECCIONMTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Direccionmtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_DIRECCION_MTC obj_TGENM_DIRECCIONMTC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        obj_TGENM_DIRECCIONMTC.ID_DIRECCION_MTC = 0;
                        obj_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_DIRECCIONMTC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_DIRECCIONMTC;

                }
            }
        }
        /*Permite insertar la dirección MTC*/
        public Dictionary<string,object> prd_inserta_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DIRECCIONMTC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_ACT;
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
        /*Permite actualizar la dirección MTC*/
        public Dictionary<string, object> prd_actualiza_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_direccion_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdDireccionmtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DIRECCIONMTC.XDIRECCIONMTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_DIRECCIONMTC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_DIRECCIONMTC.FEC_ACT;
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

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_tecnica(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_select_cord_tec_x_dir_mtc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_DIRECCIONMTC.XDIRECCIONMTC, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("Out_Cur_Codinacion_Tec", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_GENM_COORDINACION_TEC = new T_GENM_COORDINACION_TECNICA();
                        o_GENM_COORDINACION_TEC.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        o_GENM_COORDINACION_TEC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_GENM_COORDINACION_TEC.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));

                        l_GENM_COORDINACION_TECNICA.Add(o_GENM_COORDINACION_TEC);
                    }

                    cn.Close();
                    return l_GENM_COORDINACION_TECNICA;
                }
            }
        }
        /// <summary>
        /// GET DIRECCION BY SEDE
        /// </summary>
        /// <param name="XID_SEDE"></param>
        /// <returns></returns>
        public List<T_GENM_DIRECCION_MTC> PRD_PAG_DIRECCION_BY_SEDE(string XID_SEDE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_DIRECCION_BY_SEDE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Sede", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_SEDE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Direccion_MTC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> T_GENM_DIRECCIONES_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCION_MTC.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC"].ToString());
                        o_TGENM_DIRECCION_MTC.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(dr["ID_DIRECCION_MTC"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCION_MTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DIRECCION_MTC.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_DIRECCIONES_MTC.Add(o_TGENM_DIRECCION_MTC);
                    }

                    cn.Close();
                    return T_GENM_DIRECCIONES_MTC;
                }
            }
        }
        public List<T_GENM_DIRECCION_MTC> prd_lista_direccion_oaci()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_direccion_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC = new T_GENM_DIRECCION_MTC();
                        o_TGENM_DIRECCIONMTC.XDIRECCIONMTC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_TGENM_DIRECCIONMTC.ID_DIRECCION_MTC = Convert.ToInt32(dr["ID_DIRECCION_MTC_RRHH"]);
                        o_TGENM_DIRECCIONMTC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_DIRECCION_MTC.Add(o_TGENM_DIRECCIONMTC);
                    }

                    cn.Close();
                    return l_GENM_DIRECCION_MTC;
                }
            }
        }
    }
}
