using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_INFORME_OACI_V2_DA : BaseConexion
    {
        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("In_Fecha_Informe_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Genm_Informe_Oaci = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]); 
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Informe_Oaci.FLG_PROPIETARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PROPIETARIO"]));
                        o_Genm_Informe_Oaci.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Informe_Oaci.Add(o_Genm_Informe_Oaci);
                    }

                    cn.Close();

                    return l_Genm_Informe_Oaci;
                }
            }
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_USER(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_INFORME_OACI_USER", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("In_Fecha_Informe_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Genm_Informe_Oaci = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]);
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Informe_Oaci.FLG_PROPIETARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PROPIETARIO"]));
                        o_Genm_Informe_Oaci.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Genm_Informe_Oaci.Add(o_Genm_Informe_Oaci);
                    }

                    cn.Close();

                    return l_Genm_Informe_Oaci;
                }
            }
        }

        public T_GENM_INFORME_OACI prd_Get_Informe_Oaci(string XID_INFORME_OACI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_GET_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INFORME_OACI o_Genm_Informe_Oaci = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_CARGO_DGAC = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]);
                        o_Genm_Informe_Oaci.XFECHA_INFORME_INICIO = DataUtil.ObjectToString(dr["FECHA_INFORME_INICIO"]);
                        o_Genm_Informe_Oaci.XFECHA_INFORME_FINAL = DataUtil.ObjectToString(dr["FECHA_INFORME_FINAL"]);
                        o_Genm_Informe_Oaci.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Informe_Oaci.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Informe_Oaci.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.DESC_CARGO_DGAC = DataUtil.ObjectToString(dr["DESC_CARGO_DGAC"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.DESC_FECHA = DataUtil.ObjectToString(dr["DESC_FECHA"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Informe_Oaci;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Informe_Oaci(T_GENM_INFORME_OACI o_Genm_Informe_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_INSERT_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Informe_Oaci", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Informe_Oaci.XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.ID_MES;
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("In_Fecha_Informe_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
                    cmd.Parameters.Add("In_Desc_Direccion_mtc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.DESC_DIRECCION_MTC;
                    cmd.Parameters.Add("In_Desc_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.DESC_COORDINACION;
                    cmd.Parameters.Add("In_Desc_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.DESC_CARGO_DGAC;
                    cmd.Parameters.Add("In_Id_Tipo_Cargo_Dgac", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.ID_TIPO_CARGO_DGAC;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("Id_Informe_Oaci", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Informe_Oaci(T_GENM_INFORME_OACI o_Genm_Informe_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_UPDATE_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("Id_Informe_Oaci", o_Genm_Informe_Oaci.XID_INFORME_OACI);

                    return result;
                }
            }
        }

        public List<T_GENM_DIRECCION_MTC> prd_Select_Direccion_Mtc()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SELECT_DIRECCION_MTC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Direccion_Mtc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DIRECCION_MTC> l_Genm_Direccion_Mtc = new List<T_GENM_DIRECCION_MTC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DIRECCION_MTC o_Genm_Direccion_Mtc = new T_GENM_DIRECCION_MTC();
                        o_Genm_Direccion_Mtc.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC"]), VariablesWeb.AuthKey);
                        o_Genm_Direccion_Mtc.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Direccion_Mtc.Add(o_Genm_Direccion_Mtc);
                    }

                    cn.Close();

                    return l_Genm_Direccion_Mtc;
                }
            }
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_Select_Coordinacion_Tecnica(string XID_DIRECCION_MTC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SELECT_COORDINACION_TEC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Coordinacion_Tecnica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_COORDINACION_TECNICA> l_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_COORDINACION_TECNICA o_Genm_Coordinacion_Tecnica = new T_GENM_COORDINACION_TECNICA();
                        o_Genm_Coordinacion_Tecnica.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_Genm_Coordinacion_Tecnica.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Coordinacion_Tecnica.Add(o_Genm_Coordinacion_Tecnica);
                    }

                    cn.Close();

                    return l_Genm_Coordinacion_Tecnica;
                }
            }
        }

        public T_GENM_INFORME_OACI prd_Find_Informe_Oaci(string XID_TRABAJADOR, string XFECHA_INFORME_INICIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_FIND_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INFORME_OACI o_Genm_Informe_Oaci = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_CARGO_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]);
                        o_Genm_Informe_Oaci.XFECHA_INFORME_INICIO = DataUtil.ObjectToString(dr["FECHA_INFORME_INICIO"]);
                        o_Genm_Informe_Oaci.XFECHA_INFORME_FINAL = DataUtil.ObjectToString(dr["FECHA_INFORME_FINAL"]);
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.DESC_CARGO_DGAC = DataUtil.ObjectToString(dr["DESC_CARGO_DGAC"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Informe_Oaci;
                }
            }
        }

        public List<T_TEMP_INFORME_OACI> prd_Report_Informe_Oaci(T_GENM_INFORME_OACI p_Genm_Informe_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_REPORT_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_TEMP_INFORME_OACI> l_Temp_Informe_Oaci = new List<T_TEMP_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_TEMP_INFORME_OACI o_Temp_Informe_Oaci = new T_TEMP_INFORME_OACI();
                        o_Temp_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Temp_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Temp_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Temp_Informe_Oaci.ENERO = DataUtil.ObjectToInt(dr["ENERO"]);
                        o_Temp_Informe_Oaci.FEBRERO = DataUtil.ObjectToInt(dr["FEBRERO"]);
                        o_Temp_Informe_Oaci.MARZO = DataUtil.ObjectToInt(dr["MARZO"]);
                        o_Temp_Informe_Oaci.ABRIL = DataUtil.ObjectToInt(dr["ABRIL"]);
                        o_Temp_Informe_Oaci.MAYO = DataUtil.ObjectToInt(dr["MAYO"]);
                        o_Temp_Informe_Oaci.JUNIO = DataUtil.ObjectToInt(dr["JUNIO"]);
                        o_Temp_Informe_Oaci.JULIO = DataUtil.ObjectToInt(dr["JULIO"]);
                        o_Temp_Informe_Oaci.AGOSTO = DataUtil.ObjectToInt(dr["AGOSTO"]);
                        o_Temp_Informe_Oaci.SEPTIEMBRE = DataUtil.ObjectToInt(dr["SEPTIEMBRE"]);
                        o_Temp_Informe_Oaci.OCTUBRE = DataUtil.ObjectToInt(dr["OCTUBRE"]);
                        o_Temp_Informe_Oaci.NOVIEMBRE = DataUtil.ObjectToInt(dr["NOVIEMBRE"]);
                        o_Temp_Informe_Oaci.DICIEMBRE = DataUtil.ObjectToInt(dr["DICIEMBRE"]);
                        l_Temp_Informe_Oaci.Add(o_Temp_Informe_Oaci);
                    }

                    cn.Close();

                    return l_Temp_Informe_Oaci;
                }
            }
        }

        public Dictionary<string, object> prd_Enable_Informe_Oaci(T_GENM_INFORME_OACI o_Genm_Informe_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_ENABLE_INFORME_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_INFORME_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Informe_Oaci.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_CT(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_INFORME_OACI_CT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("In_Fecha_Informe_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Genm_Informe_Oaci = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]);
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Informe_Oaci.FLG_PROPIETARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PROPIETARIO"]));
                        o_Genm_Informe_Oaci.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[8].Value));
                        l_Genm_Informe_Oaci.Add(o_Genm_Informe_Oaci);
                    }

                    cn.Close();

                    return l_Genm_Informe_Oaci;
                }
            }
        }

        public List<T_GENM_INFORME_OACI> prd_Search_Informe_Oaci_DL(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_INFORME_OACI_DL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Informe_Oaci.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Fecha_Informe_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                    cmd.Parameters.Add("In_Fecha_Informe_Final", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
                    cmd.Parameters.Add("In_Id_Direccion_Mtc", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Informe_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INFORME_OACI> l_Genm_Informe_Oaci = new List<T_GENM_INFORME_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INFORME_OACI o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                        o_Genm_Informe_Oaci.XID_INFORME_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INFORME_OACI"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA_RRHH"]), VariablesWeb.AuthKey);
                        o_Genm_Informe_Oaci.ID_ANO = DataUtil.ObjectToInt(dr["ID_ANO"]);
                        o_Genm_Informe_Oaci.ID_MES = DataUtil.ObjectToInt(dr["ID_MES"]);
                        o_Genm_Informe_Oaci.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Informe_Oaci.DESC_ANIO = DataUtil.ObjectToString(dr["DESC_ANIO"]);
                        o_Genm_Informe_Oaci.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Informe_Oaci.DESC_COORDINACION = DataUtil.ObjectToString(dr["DESC_COORDINACION"]);
                        o_Genm_Informe_Oaci.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Informe_Oaci.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToInt(dr["ID_SEGUIMIENTO_OACI"]);
                        o_Genm_Informe_Oaci.FLG_ENVIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENVIADO"]));
                        o_Genm_Informe_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Informe_Oaci.FLG_PROPIETARIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PROPIETARIO"]));
                        o_Genm_Informe_Oaci.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Informe_Oaci.Add(o_Genm_Informe_Oaci);
                    }

                    cn.Close();

                    return l_Genm_Informe_Oaci;
                }
            }
        }
    }
}
