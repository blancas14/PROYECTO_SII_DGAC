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
    public class T_GENM_HELIPUERTO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_HELIPUERTO> prd_sel_pag_helipuerto(string txtHelipuerto, string txtPais, string txtDepartamento, string txtProvincia, string txt_Distrito, int NumPag = 1, int CantRegxPag = 10, string txtOaci = "", string txtIata= "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_PLAN_VIGILANCIA_DS.prd_pagina_helipuertos", cn))
                {
                    string TXT_HELIPUERTO = txtHelipuerto.Equals(string.Empty) == true ? "0" : txtHelipuerto.ToUpper();
                    string CB_PAIS = txtPais.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPais.ToString().Trim(), VariablesWeb.AuthKey);
                    string CB_DEPARTAMENTO = txtDepartamento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDepartamento.ToString().Trim(), VariablesWeb.AuthKey);
                    string CB_PROVINCIA = txtProvincia.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    string CB_DISTRITO = txt_Distrito.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txt_Distrito.ToString().Trim(), VariablesWeb.AuthKey);
                    string TXT_OACI = txtOaci.Equals(string.Empty) == true ? "0" : txtOaci.ToUpper();
                    string TXT_IATA = txtIata.Equals(string.Empty) == true ? "0" : txtIata.ToUpper();

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_desc_helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = TXT_HELIPUERTO.ToUpper();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_DEPARTAMENTO);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_PROVINCIA);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_DISTRITO);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_PAIS);
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = TXT_OACI.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = TXT_IATA.ToUpper();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELIPUERTO> l_HELIPUERTO = new List<T_GENM_HELIPUERTO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELIPUERTO o_HELIPUERTO = new T_GENM_HELIPUERTO();
                        o_HELIPUERTO.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_HELIPUERTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_HELIPUERTO.XDESCRIPCION_PAIS = dr["DESCRIPCION_PAIS"].ToString().Trim();
                        o_HELIPUERTO.XDESCRIPCION_DEPARTAMENTO = dr["DESCRIPCION_DEPARTAMENTO"].ToString().Trim();
                        o_HELIPUERTO.XDESCRIPCION_PROVINCIA = dr["DESCRIPCION_PROVINCIA"].ToString().Trim();
                        o_HELIPUERTO.XDESCRIPCION_DISTRITO = dr["DESCRIPCION_DISTRITO"].ToString().Trim();
                        o_HELIPUERTO.OACI = DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        o_HELIPUERTO.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        o_HELIPUERTO.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());
                        l_HELIPUERTO.Add(o_HELIPUERTO);
                    }

                    cn.Close();
                    return l_HELIPUERTO;
                }
            }
        }

        /*Permite insertar los registros del Helipuertos*/
        public Dictionary<string, object> prd_inserta_helipuerto(T_GENM_HELIPUERTO o_TGENM_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_PLAN_VIGILANCIA_DS.prd_inserta_helipuerto", cn))
                {

                    string DEPARTAMENTO = o_TGENM_HELIPUERTO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TGENM_HELIPUERTO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TGENM_HELIPUERTO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELIPUERTO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }


        /*Permite actualizar los registros del Helipuertos*/
        public Dictionary<string, object> prd_actualiza_helipuerto(T_GENM_HELIPUERTO o_TGENM_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_PLAN_VIGILANCIA_DS.prd_actualiza_helipuerto", cn))
                {

                    string DEPARTAMENTO = o_TGENM_HELIPUERTO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TGENM_HELIPUERTO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TGENM_HELIPUERTO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XHELIPUERTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELIPUERTO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELIPUERTO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELIPUERTO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[11].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[12].Value.ToString().Trim());

                    return result;

                }
            }
        }


        /*Permite listar los registros del Helipuerto por el identificador propio del Helipuerto*/
        public T_GENM_HELIPUERTO prd_detalle_helipuerto(T_GENM_HELIPUERTO o_GENM_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_PLAN_VIGILANCIA_DS.prd_detalle_helipuerto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_GENM_HELIPUERTO.XHELIPUERTO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_HELIPUERTO obj_TGENM_HELIPUERTO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_HELIPUERTO = new T_GENM_HELIPUERTO();
                        obj_TGENM_HELIPUERTO.ID_HELIPUERTO = 0;
                        obj_TGENM_HELIPUERTO.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TGENM_HELIPUERTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGENM_HELIPUERTO.OACI = dr["OACI"].ToString();
                        obj_TGENM_HELIPUERTO.IATA = dr["IATA"].ToString();
                    }

                    cn.Close();
                    return obj_TGENM_HELIPUERTO;

                }
            }
        }

        public List<T_GENM_HELIPUERTO> prd_sel_cb_helipuerto()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_lista_Helipuerto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_HELIPUERTO> l_TGENM_HELIPUERTO = new List<T_GENM_HELIPUERTO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELIPUERTO obj_TGENM_HELIPUERTO = new T_GENM_HELIPUERTO();
                        obj_TGENM_HELIPUERTO.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_HELIPUERTO.ID_CIUDAD = DataUtil.ObjectToInt32((dr["ID_CIUDAD"].ToString().Trim()));
                        obj_TGENM_HELIPUERTO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESC_CIUDAD"].ToString().Trim();
                        obj_TGENM_HELIPUERTO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_TGENM_HELIPUERTO.Add(obj_TGENM_HELIPUERTO);
                    }

                    cn.Close();
                    return l_TGENM_HELIPUERTO;

                }
            }
        }
        /* Desarrollador: Cristhian Huangal
         * Fecha: 25/04/2016
         * Permite listar los registros de los Helipuertos(Capa Datos)
         */
        public List<T_GENM_HELIPUERTO> prd_select_Helipuerto()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_Helipuerto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_HELIPUERTO> l_T_Genm_Helipuerto = new List<T_GENM_HELIPUERTO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"].ToString().Trim());
                        o_T_Genm_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.ID_PAIS = Convert.ToInt32(dr["ID_PAIS"].ToString().Trim());
                        o_T_Genm_Helipuerto.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Helipuerto.IATA = dr["IATA"].ToString().Trim();
                        o_T_Genm_Helipuerto.OACI = dr["OACI"].ToString().Trim();
                        o_T_Genm_Helipuerto.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Genm_Helipuerto.ID_CIUDAD = DataUtil.ObjectToInt32((dr["ID_CIUDAD"].ToString().Trim()));
                        o_T_Genm_Helipuerto.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Helipuerto.Add(o_T_Genm_Helipuerto);
                    }

                    cn.Close();
                    return l_T_Genm_Helipuerto;

                }
            }
        }

    }
}
