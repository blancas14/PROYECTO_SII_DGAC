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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_AERODROMO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite paginar los registros del aerodromo*/

        public List<T_MAE_AERODROMO> prd_sel_pag_aerodromo(string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_pag_aerodromo", cn))
                {

                    string DEPARTAMENTO = txtDepartamento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDepartamento.ToString().Trim(), VariablesWeb.AuthKey);
                    //string PROVINCIA = txtProvincia.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    //string DISTRITO = txtDistrito.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDistrito.ToString().Trim(), VariablesWeb.AuthKey);
                    string PAIS = txtPais.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPais.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA;
                    string DISTRITO;
                    if (txtProvincia.Equals(string.Empty) == true || txtProvincia.ToString().Trim() == "[SELECCIONE]")
                    {
                        PROVINCIA = "0";
                    }
                    else{
                        PROVINCIA = CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    if (txtDistrito.Equals(string.Empty) == true || txtDistrito.ToString().Trim() == "[SELECCIONE]")
                    {
                        DISTRITO = "0";
                    }
                    else
                    {
                        DISTRITO = CShrapEncryption.DecryptString(txtDistrito.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtOaci.Trim().ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtIata.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PAIS);
                    cmd.Parameters.Add("Out_Cur_Tipo_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        o_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        o_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPAIS = dr["DESCRIPCION_PAIS"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDEPARTAMENTO = dr["DESCRIPCION_DEPARTAMENTO"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPROVINCIA = dr["DESCRIPCION_PROVINCIA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDISTRITO = dr["DESCRIPCION_DISTRITO"].ToString().Trim();
                        o_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_AERODROMO.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_MAE_AERODROMO.Add(o_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_MAE_AERODROMO;
                }
            }
        }

        /*Permite listar los registros del aeródromo por el identificador propio del aeródromo*/
        public T_MAE_AERODROMO prd_sel_det_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_AERODROMO obj_TMAE_AERODROMO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = 0;
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_AERODROMO;

                }
            }
        }

        /*Permite insertar los registros del aeródromo*/
        public Dictionary<string, object> prd_inserta_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_aerodromo", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        /*Permite actualizar los registros del aeródromo*/
        public Dictionary<string, object> prd_actualiza_aerodromo(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actualiza_aerodromo", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }


        /*Permite listar los registros del aeródromo por el identificador propio del aeródromo*/
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromo()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_select_Aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"].ToString().Trim());
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESC_CIUDAD"].ToString().Trim() + " - " + dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_AERODROMO.ID_CIUDAD = DataUtil.ObjectToInt32((dr["ID_CIUDAD"].ToString().Trim()));
                        obj_TMAE_AERODROMO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_TMAE_AERODROMO.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_TMAE_AERODROMO;

                }
            }
        }

        public List<T_MAE_AERODROMO> prd_get_aerodromo_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_aerodromo_nav_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.DESCRIPCION = dr["DESCRIPCION_AERODROMO_CIUDAD"].ToString().Trim();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_get_aero_PV_aerodro_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_aero_PV_aerodro_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Habilitacion;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.DESCRIPCION = dr["DESCRIPCION_AERODROMO_CIUDAD"].ToString().Trim();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_get_aerod_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_aerod_nav_cumpl_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Actividad;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.DESCRIPCION = dr["DESCRIPCION_AERODROMO_CIUDAD"].ToString().Trim();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_get_aerod_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_get_aerod_nav_prog_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));                    
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Mes;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Id_Giro);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.DESCRIPCION = dr["DESCRIPCION_AERODROMO_CIUDAD"].ToString().Trim();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }

        /*Permite listar los aeródromos según el departamento*/
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromoDep(string XID_DEPARTAMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_AerodromoDep", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_DEPARTAMENTO.Trim().Length==0 ? "00" : CShrapEncryption.DecryptString(XID_DEPARTAMENTO.Trim(), VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"].ToString().Trim());
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESC_CIUDAD"].ToString().Trim() + " - " + dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_AERODROMO.ID_CIUDAD = DataUtil.ObjectToInt32((dr["ID_CIUDAD"].ToString().Trim()));
                        obj_TMAE_AERODROMO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_TMAE_AERODROMO.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_TMAE_AERODROMO;

                }
            }
        }

        /*Permite listar los aeródromos según el departamento*/
        public List<T_MAE_AERODROMO> prd_sel_cb_aerodromoCiudad(string XCIUDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_AerodromoCiudad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCIUDAD.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"].ToString().Trim());
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESC_CIUDAD"].ToString().Trim() + " - " + dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_AERODROMO.ID_CIUDAD = DataUtil.ObjectToInt32((dr["ID_CIUDAD"].ToString().Trim()));
                        obj_TMAE_AERODROMO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_TMAE_AERODROMO.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_TMAE_AERODROMO;

                }
            }
        }

        //AERODROMOS SEGÚN RAP

        public List<T_MAE_AERODROMO> PRD_RPT_BASE_OPERACION_X_RAP(string XRAP ,string In_Id_Anio, string In_Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PARQUE_AEREO.PRD_RPT_BASE_OPERACION_X_RAP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Rap", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XRAP, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(In_Id_Anio);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(In_Id_Mes); ;
                    cmd.Parameters.Add("Out_Cur_Base_Operacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO= new T_MAE_AERODROMO();
                        //obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XAERODROMO = DataUtil.ObjectToInt32(dr["ID_AERODROMO"]).ToString();
                        obj_TMAE_AERODROMO.DESCRIPCION = DataUtil.NullString(dr["BASE_OPERACION"]);
                        l_Aerodromo.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_Aerodromo;

                }
            }
        }

        #region MANTENIMIENTO DE AERODROMOS (NO TOCAR - SOBRE TODO TU CUCARDIÑO IVAN)


        /// <summary>
        /// Devuelve un listado de aerodromos
        /// </summary>
        /// <param name="o_TMAE_AERODROMO"></param>
        /// <returns></returns>
        public T_MAE_AERODROMO PRD_MS_SELECT_AERODROMO(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_MS_SELECT_AERODROMO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Operador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Seccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_AERODROMO obj_TMAE_AERODROMO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = 0;
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TMAE_AERODROMO.XTIPOAERODROMO = CShrapEncryption.EncryptString(dr["ID_TIPO_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_TMAE_AERODROMO.LAT_ORIENTACION = DataUtil.NullString(dr["LAT_ORIENTACION"]);
                        obj_TMAE_AERODROMO.LAT_GRADO = DataUtil.NullString(dr["LAT_GRADO"]);
                        obj_TMAE_AERODROMO.LAT_MIN = DataUtil.NullString(dr["LAT_MIN"]);
                        obj_TMAE_AERODROMO.LAT_SEG = DataUtil.NullString(dr["LAT_SEG"]);
                        obj_TMAE_AERODROMO.LONG_ORIENTACION = DataUtil.NullString(dr["LONG_ORIENTACION"]);
                        obj_TMAE_AERODROMO.LONG_GRADO = DataUtil.NullString(dr["LONG_GRADO"]);
                        obj_TMAE_AERODROMO.LONG_MIN = DataUtil.NullString(dr["LONG_MIN"]);
                        obj_TMAE_AERODROMO.LONG_SEG = DataUtil.NullString(dr["LONG_SEG"]);

                        obj_TMAE_AERODROMO.DESC_ELEVACION = DataUtil.NullString(dr["DESC_ELEVACION"]);
                        obj_TMAE_AERODROMO.DESC_TEMPERATURA = DataUtil.NullString(dr["DESC_TEMPERATURA"]);
                        obj_TMAE_AERODROMO.DESC_HORAS_FUNC = DataUtil.NullString(dr["DESC_HORAS_FUNC"]);
                        obj_TMAE_AERODROMO.DESC_PLAT_SUPERFICIE = DataUtil.NullString(dr["DESC_PLAT_SUPERFICIE"]);
                        obj_TMAE_AERODROMO.DESC_PLAT_RESISTENCIA = DataUtil.NullString(dr["DESC_PLAT_RESISTENCIA"]);
                        obj_TMAE_AERODROMO.DESC_RODAJE_ANCHURA = DataUtil.NullString(dr["DESC_RODAJE_ANCHURA"]);
                        obj_TMAE_AERODROMO.DESC_RODAJE_SUPERFICIE = DataUtil.NullString(dr["DESC_RODAJE_SUPERFICIE"]);
                        obj_TMAE_AERODROMO.DESC_RODAJE_RESISTENCIA = DataUtil.NullString(dr["DESC_RODAJE_RESISTENCIA"]);

                        obj_TMAE_AERODROMO.DESC_COOR_AREA_HELICOP = DataUtil.NullString(dr["DESC_COOR_AREA_HELICOP"]);
                        obj_TMAE_AERODROMO.DESC_ELEV_AREA_HELICOP = DataUtil.NullString(dr["DESC_ELEV_AREA_HELICOP"]);
                        obj_TMAE_AERODROMO.DESC_DIMEN_AREA_HELICOP = DataUtil.NullString(dr["DESC_DIMEN_AREA_HELICOP"]);
                    }

                    obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO = new T_GENM_OPERADOR_AERODROMO();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]).ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.XID_TITULARIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_TITULARIDAD"]).ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.XID_USO = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_USO"]).ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.XID_ESTADO_AUTO_CERT = CShrapEncryption.EncryptString(DataUtil.ObjectToInt32(dr["ID_ESTADO_AUTO_CERT"]).ToString(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.RD = DataUtil.NullString(dr["RD"]).ToString();
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.FEC_RD = DataUtil.ObjectToDateTime(dr["FEC_RD"]);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.FEC_INICIO = DataUtil.ObjectToDateTime(dr["FEC_INICIO"]);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.FEC_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FEC_VENCIMIENTO"]);
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"]).ToString();
                        obj_TMAE_AERODROMO.o_GENM_OPERADOR_AERODROMO.NOM_FILE = DataUtil.NullString(dr["NOM_FILE"]).ToString();
                    }

                    obj_TMAE_AERODROMO.NameRD = new List<string>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        //obj_TMAE_AERODROMO.
                        obj_TMAE_AERODROMO.NameRD.Add(DataUtil.NullString(dr["RD"]) + "|" + DataUtil.NullString(dr["NOM_FILE"]));
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        obj_TMAE_AERODROMO.SECCION_CARACTERISTICA = DataUtil.NullString(dr["CARACTERISTICAS_FISICAS"]).ToString();
                        obj_TMAE_AERODROMO.SECCION_DISTANCIAS = DataUtil.NullString(dr["DISTANCIAS_DECLARADAS"]).ToString();
                        obj_TMAE_AERODROMO.SECCION_PLATAFORMA = DataUtil.NullString(dr["PLATAFORMA"]).ToString();
                        obj_TMAE_AERODROMO.SECCION_CALLES = DataUtil.NullString(dr["CALLES_RODAJE"]).ToString();
                        obj_TMAE_AERODROMO.SECCION_RADIOAYUDA = DataUtil.NullString(dr["RADIOAYUDAS"]).ToString();
                        obj_TMAE_AERODROMO.SECCION_ATERRIZAJE = DataUtil.NullString(dr["ATERRIZAJE_HELICOPTEROS"]).ToString();
                    }

                    cn.Close();
                    return obj_TMAE_AERODROMO;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERTA_AERODROMO_NAC(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lPista, XElement LDistancia, XElement LAyuda, XElement LPlataforma, XElement LRodaje, XElement xEleSeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_inserta_aerodromo", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TMAE_AERODROMO.IATA).ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Id_Tipo_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XTIPOAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Lat_Orientacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_ORIENTACION);
                    cmd.Parameters.Add("In_Lat_Grado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_GRADO);
                    cmd.Parameters.Add("In_Lat_Min", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_MIN);
                    cmd.Parameters.Add("In_Lat_Seg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_SEG);
                    cmd.Parameters.Add("In_Long_Orientacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_ORIENTACION);
                    cmd.Parameters.Add("In_Long_Grado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_GRADO);
                    cmd.Parameters.Add("In_Long_Min", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_MIN);
                    cmd.Parameters.Add("In_Long_Seg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_SEG);
                    cmd.Parameters.Add("In_Desc_Elevacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_ELEVACION);
                    cmd.Parameters.Add("In_Desc_Temperatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_TEMPERATURA);
                    cmd.Parameters.Add("In_Desc_Horas_Func", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_HORAS_FUNC);
                    cmd.Parameters.Add("In_Desc_Plat_Superficie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_PLAT_SUPERFICIE);
                    cmd.Parameters.Add("In_Desc_Plat_Resistencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_PLAT_RESISTENCIA);
                    cmd.Parameters.Add("In_Desc_Rodaje_Anchura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_ANCHURA);
                    cmd.Parameters.Add("In_Desc_Rodaje_Superficie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_SUPERFICIE);
                    cmd.Parameters.Add("In_Desc_Rodaje_Resistencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_RESISTENCIA);
                    cmd.Parameters.Add("In_Desc_Coord_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_COOR_AREA_HELICOP);
                    cmd.Parameters.Add("In_Desc_Elev_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_ELEV_AREA_HELICOP);
                    cmd.Parameters.Add("In_Desc_Dimen_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_DIMEN_AREA_HELICOP);

                    cmd.Parameters.Add("Out_Id_Aerodromo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cmd.Parameters.Add("In_XmlPista", OracleDbType.XmlType, ParameterDirection.Input).Value = lPista.ToString();
                    cmd.Parameters.Add("In_XmlDistancia", OracleDbType.XmlType, ParameterDirection.Input).Value = LDistancia.ToString();
                    cmd.Parameters.Add("In_XmlAyuda", OracleDbType.XmlType, ParameterDirection.Input).Value = LAyuda.ToString();

                    cmd.Parameters.Add("In_XmlPlataforma", OracleDbType.XmlType, ParameterDirection.Input).Value = LPlataforma.ToString();
                    cmd.Parameters.Add("In_XmlRodaje", OracleDbType.XmlType, ParameterDirection.Input).Value = LRodaje.ToString();

                    cmd.Parameters.Add("In_XmlSeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleSeccion.ToString();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("XAERODROMO", CShrapEncryption.EncryptString(cmd.Parameters[35].Value.ToString(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        /*Permite actualizar los registros del aeródromo*/
        public Dictionary<string, object> PRD_ACTUALIZA_AERODROMO_NAC(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lPista, XElement LDistancia, XElement LAyuda, XElement LPlataforma, XElement LRodaje, XElement xEleSeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_actualiza_aerodromo", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TMAE_AERODROMO.IATA).ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Id_Tipo_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XTIPOAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Lat_Orientacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_ORIENTACION);
                    cmd.Parameters.Add("In_Lat_Grado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_GRADO);
                    cmd.Parameters.Add("In_Lat_Min", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_MIN);
                    cmd.Parameters.Add("In_Lat_Seg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LAT_SEG);
                    cmd.Parameters.Add("In_Long_Orientacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_ORIENTACION);
                    cmd.Parameters.Add("In_Long_Grado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_GRADO);
                    cmd.Parameters.Add("In_Long_Min", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_MIN);
                    cmd.Parameters.Add("In_Long_Seg", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.LONG_SEG);
                    cmd.Parameters.Add("In_Desc_Elevacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_ELEVACION);
                    cmd.Parameters.Add("In_Desc_Temperatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_TEMPERATURA);
                    cmd.Parameters.Add("In_Desc_Horas_Func", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_HORAS_FUNC);
                    cmd.Parameters.Add("In_Desc_Plat_Superficie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_PLAT_SUPERFICIE);
                    cmd.Parameters.Add("In_Desc_Plat_Resistencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_PLAT_RESISTENCIA);
                    cmd.Parameters.Add("In_Desc_Rodaje_Anchura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_ANCHURA);
                    cmd.Parameters.Add("In_Desc_Rodaje_Superficie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_SUPERFICIE);
                    cmd.Parameters.Add("In_Desc_Rodaje_Resistencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_RODAJE_RESISTENCIA);
                    cmd.Parameters.Add("In_Desc_Coord_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_COOR_AREA_HELICOP);
                    cmd.Parameters.Add("In_Desc_Elev_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_ELEV_AREA_HELICOP);
                    cmd.Parameters.Add("In_Desc_Dimen_Area_Helicop", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TMAE_AERODROMO.DESC_DIMEN_AREA_HELICOP);


                    cmd.Parameters.Add("In_XmlPista", OracleDbType.XmlType, ParameterDirection.Input).Value = lPista.ToString();
                    cmd.Parameters.Add("In_XmlDistancia", OracleDbType.XmlType, ParameterDirection.Input).Value = LDistancia.ToString();
                    cmd.Parameters.Add("In_XmlAyuda", OracleDbType.XmlType, ParameterDirection.Input).Value = LAyuda.ToString();

                    cmd.Parameters.Add("In_XmlPlataforma", OracleDbType.XmlType, ParameterDirection.Input).Value = LPlataforma.ToString();
                    cmd.Parameters.Add("In_XmlRodaje", OracleDbType.XmlType, ParameterDirection.Input).Value = LRodaje.ToString();
                    
                    cmd.Parameters.Add("In_XmlSeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleSeccion.ToString();


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_PISTA_CARACTERISTICA> PRD_SELECT_PISTA_CARAC(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_PISTA_CARAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Pista", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PISTA_CARACTERISTICA> l_ENM_PISTA_CARACTERISTICA = new List<T_GENM_PISTA_CARACTERISTICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PISTA_CARACTERISTICA o_GENM_PISTA_CARACTERISTICA = new T_GENM_PISTA_CARACTERISTICA();
                        o_GENM_PISTA_CARACTERISTICA.XID_PISTA_CARACTERISTICA = CShrapEncryption.EncryptString(dr["ID_PISTA_CARACTERISTICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_CARACTERISTICA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_CARACTERISTICA.NR_RWY = DataUtil.NullString(dr["NR_RWY"]);
                        o_GENM_PISTA_CARACTERISTICA.BRG_GEO_MAG = DataUtil.NullString(dr["BRG_GEO_MAG"]);
                        o_GENM_PISTA_CARACTERISTICA.DIMEN_RWY = DataUtil.NullString(dr["DIMEN_RWY"]);
                        o_GENM_PISTA_CARACTERISTICA.RESIS_PCN_SFC = DataUtil.NullString(dr["RESIS_PCN_SFC"]);
                        o_GENM_PISTA_CARACTERISTICA.COORDENADAS = DataUtil.NullString(dr["COORDENADAS"]);
                        o_GENM_PISTA_CARACTERISTICA.ELEVACION = DataUtil.NullString(dr["ELEVACION"]);

                        l_ENM_PISTA_CARACTERISTICA.Add(o_GENM_PISTA_CARACTERISTICA);
                    }

                    cn.Close();
                    return l_ENM_PISTA_CARACTERISTICA;
                }
            }
        }

        public List<T_GENM_PISTA_DISTANCIA> PRD_SELECT_PISTA_DISTANCIA(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_PISTA_DISTANCIA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Distancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PISTA_DISTANCIA> l_GENM_PISTA_DISTANCIA = new List<T_GENM_PISTA_DISTANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PISTA_DISTANCIA o_GENM_PISTA_DISTANCIA = new T_GENM_PISTA_DISTANCIA();
                        o_GENM_PISTA_DISTANCIA.XID_PISTA_DISTANCIA = CShrapEncryption.EncryptString(dr["ID_PISTA_DISTANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_DISTANCIA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_DISTANCIA.RWY = DataUtil.NullString(dr["RWY"]);
                        o_GENM_PISTA_DISTANCIA.TORA = DataUtil.NullString(dr["TORA"]);
                        o_GENM_PISTA_DISTANCIA.TODA = DataUtil.NullString(dr["TODA"]);
                        o_GENM_PISTA_DISTANCIA.ASDA = DataUtil.NullString(dr["ASDA"]);
                        o_GENM_PISTA_DISTANCIA.LDA = DataUtil.NullString(dr["LDA"]);
                        o_GENM_PISTA_DISTANCIA.OBSERVACIONES = DataUtil.NullString(dr["OBSERVACIONES"]);

                        l_GENM_PISTA_DISTANCIA.Add(o_GENM_PISTA_DISTANCIA);
                    }

                    cn.Close();
                    return l_GENM_PISTA_DISTANCIA;
                }
            }
        }

        public List<T_GENM_RADIOAYUDA_NAV> PRD_SELECT_AYUDA_AEROD(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_AYUDA_AEROD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Ayuda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RADIOAYUDA_NAV> l_GENM_RADIOAYUDA_NAV = new List<T_GENM_RADIOAYUDA_NAV>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RADIOAYUDA_NAV o_GENM_RADIOAYUDA_NAV = new T_GENM_RADIOAYUDA_NAV();
                        o_GENM_RADIOAYUDA_NAV.XID_RADIOAYUDA_NAV = CShrapEncryption.EncryptString(dr["ID_RADIOAYUDA_NAV"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RADIOAYUDA_NAV.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RADIOAYUDA_NAV.VAR = DataUtil.NullString(dr["VAR"]);
                        o_GENM_RADIOAYUDA_NAV.ID = DataUtil.NullString(dr["ID"]);
                        o_GENM_RADIOAYUDA_NAV.FRECUENCIA = DataUtil.NullString(dr["FRECUENCIA"]);
                        o_GENM_RADIOAYUDA_NAV.HORAS_FUNC = DataUtil.NullString(dr["HORAS_FUNC"]);
                        o_GENM_RADIOAYUDA_NAV.COORDENADAS = DataUtil.NullString(dr["COORDENADAS"]);
                        o_GENM_RADIOAYUDA_NAV.ELEVACION = DataUtil.NullString(dr["ELEVACION"]);
                        o_GENM_RADIOAYUDA_NAV.OBSERVACIONES = DataUtil.NullString(dr["OBSERVACIONES"]);

                        l_GENM_RADIOAYUDA_NAV.Add(o_GENM_RADIOAYUDA_NAV);
                    }

                    cn.Close();
                    return l_GENM_RADIOAYUDA_NAV;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_SERVICIOS_AYUDA(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lServicio, string tipo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_SERVICIOS_AYUDA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Tipo", OracleDbType.Varchar2, ParameterDirection.Input).Value = tipo;
                    cmd.Parameters.Add("In_Xml_Servicio", OracleDbType.XmlType, ParameterDirection.Input).Value = lServicio.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("XAERODROMO", o_TMAE_AERODROMO.XAERODROMO);

                    return result;

                }
            }
        }

        public List<T_GENM_TIPO_SERVICIO_AYUDA> PRD_SELECT_SERVICIO_AYUDA(string XAERODROMO, char Tipo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_SERVICIO_AYUDA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tipo", OracleDbType.Char, ParameterDirection.Input).Value = Tipo;
                    cmd.Parameters.Add("Out_Cur_Ayuda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TIPO_SERVICIO_AYUDA> l_GENM_TIPO_SERVICIO_AYUDA = new List<T_GENM_TIPO_SERVICIO_AYUDA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA = new T_GENM_TIPO_SERVICIO_AYUDA();
                        o_GENM_TIPO_SERVICIO_AYUDA.XID_TIPO_SERVICIO_AYUDA = CShrapEncryption.EncryptString(dr["ID_TIPO_SERVICIO_AYUDA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TIPO_SERVICIO_AYUDA.DESCRIPCION = DataUtil.NullString(dr["DESCRIPCION"]);

                        l_GENM_TIPO_SERVICIO_AYUDA.Add(o_GENM_TIPO_SERVICIO_AYUDA);
                    }

                    cn.Close();
                    return l_GENM_TIPO_SERVICIO_AYUDA;
                }
            }
        }

        /*Permite paginar los registros del aerodromo (MAPA - PERU / INTERNACIONALES)*/

        public List<T_MAE_AERODROMO> PRD_PAG_AERODROMO_NAC_INT(string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais, string XTIPOAERODROMO, bool FLG_ESTADO, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_sel_pag_aerodromo", cn))
                {
                    string _XTIPOAERODROMO = XTIPOAERODROMO.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(XTIPOAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);
                    string DEPARTAMENTO = txtDepartamento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDepartamento.ToString().Trim(), VariablesWeb.AuthKey);
                    string PAIS = txtPais.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPais.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA;
                    string DISTRITO;
                    if (txtProvincia.Equals(string.Empty) == true || txtProvincia.ToString().Trim() == "[SELECCIONE]")
                    {
                        PROVINCIA = "0";
                    }
                    else
                    {
                        PROVINCIA = CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    if (txtDistrito.Equals(string.Empty) == true || txtDistrito.ToString().Trim() == "[SELECCIONE]")
                    {
                        DISTRITO = "0";
                    }
                    else
                    {
                        DISTRITO = CShrapEncryption.DecryptString(txtDistrito.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtOaci.Trim().ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtIata.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PAIS);
                    cmd.Parameters.Add("Out_Cur_Tipo_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_TipoAerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(_XTIPOAERODROMO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(FLG_ESTADO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        o_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        o_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPAIS = dr["DESCRIPCION_PAIS"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDEPARTAMENTO = dr["DESCRIPCION_DEPARTAMENTO"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPROVINCIA = dr["DESCRIPCION_PROVINCIA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDISTRITO = dr["DESCRIPCION_DISTRITO"].ToString().Trim();
                        o_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_AERODROMO.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_MAE_AERODROMO.Add(o_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_MAE_AERODROMO;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_sel_pag_aerodromoInt(string descripcion, string txtOaci, string txtIata, string txtDepartamento, string txtProvincia, string txtDistrito, string txtPais, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_sel_pag_aerodromoInt", cn))
                {

                    string DEPARTAMENTO = txtDepartamento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDepartamento.ToString().Trim(), VariablesWeb.AuthKey);
                    //string PROVINCIA = txtProvincia.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    //string DISTRITO = txtDistrito.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtDistrito.ToString().Trim(), VariablesWeb.AuthKey);
                    string PAIS = txtPais.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPais.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA;
                    string DISTRITO;
                    if (txtProvincia.Equals(string.Empty) == true || txtProvincia.ToString().Trim() == "[SELECCIONE]")
                    {
                        PROVINCIA = "0";
                    }
                    else
                    {
                        PROVINCIA = CShrapEncryption.DecryptString(txtProvincia.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    if (txtDistrito.Equals(string.Empty) == true || txtDistrito.ToString().Trim() == "[SELECCIONE]")
                    {
                        DISTRITO = "0";
                    }
                    else
                    {
                        DISTRITO = CShrapEncryption.DecryptString(txtDistrito.ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = descripcion.Trim().ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtOaci.Trim().ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = txtIata.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PAIS);
                    cmd.Parameters.Add("Out_Cur_Tipo_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        o_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        o_TMAE_AERODROMO.IATA = dr["IATA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPAIS = dr["DESCRIPCION_PAIS"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDEPARTAMENTO = dr["DESCRIPCION_DEPARTAMENTO"].ToString().Trim();
                        o_TMAE_AERODROMO.DESPROVINCIA = dr["DESCRIPCION_PROVINCIA"].ToString().Trim();
                        o_TMAE_AERODROMO.DESDISTRITO = dr["DESCRIPCION_DISTRITO"].ToString().Trim();
                        o_TMAE_AERODROMO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TMAE_AERODROMO.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_MAE_AERODROMO.Add(o_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_MAE_AERODROMO;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_aerodromoInt(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_inserta_aerodromoInt", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_aerodromoInt(T_MAE_AERODROMO o_TMAE_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.prd_actualiza_aerodromoInt", cn))
                {

                    string DEPARTAMENTO = o_TMAE_AERODROMO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDEPARTAMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    string PROVINCIA = o_TMAE_AERODROMO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPROVINCIA.ToString().Trim(), VariablesWeb.AuthKey);
                    string DISTRITO = o_TMAE_AERODROMO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XDISTRITO.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Iata", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.IATA.ToUpper();
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_AERODROMO.OACI.ToUpper();
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XPAIS.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DEPARTAMENTO;
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = PROVINCIA;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DISTRITO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_AERODROMO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XCIUDAD.ToString().Trim(), VariablesWeb.AuthKey);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public List<T_GEND_PLATAFORMA_AERODROMO> PRD_SELECT_PLATAFORMA_AEROD(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_PLATAFORMA_AEROD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Plataforma", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PLATAFORMA_AERODROMO> l_GEND_PLATAFORMA_AERODROMO = new List<T_GEND_PLATAFORMA_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PLATAFORMA_AERODROMO o_GEND_PLATAFORMA_AERODROMO = new T_GEND_PLATAFORMA_AERODROMO();
                        o_GEND_PLATAFORMA_AERODROMO.XID_PLATAFORMA_AERODROMO = CShrapEncryption.EncryptString(dr["ID_PLATAFORMA_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PLATAFORMA_AERODROMO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_PLATAFORMA_AERODROMO.DESC_SUPERFICIE = DataUtil.NullString(dr["DESC_SUPERFICIE"]);
                        o_GEND_PLATAFORMA_AERODROMO.DESC_RESISTENCIA = DataUtil.NullString(dr["DESC_RESISTENCIA"]);
                        

                        l_GEND_PLATAFORMA_AERODROMO.Add(o_GEND_PLATAFORMA_AERODROMO);
                    }

                    cn.Close();
                    return l_GEND_PLATAFORMA_AERODROMO;
                }
            }
        }

        public List<T_GEND_CALLE_AERODROMO> PRD_SELECT_RODAJE_AEROD(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_RODAJE_AEROD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Rodaje", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CALLE_AERODROMO> l_GEND_CALLE_AERODROMO = new List<T_GEND_CALLE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CALLE_AERODROMO o_GENM_PISTA_DISTANCIA = new T_GEND_CALLE_AERODROMO();
                        o_GENM_PISTA_DISTANCIA.XID_CALLE_AERODROMO = CShrapEncryption.EncryptString(dr["ID_CALLE_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_DISTANCIA.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_PISTA_DISTANCIA.NR_TWY = DataUtil.NullString(dr["NR_TWY"]);
                        o_GENM_PISTA_DISTANCIA.DESC_ANCHURA = DataUtil.NullString(dr["DESC_ANCHURA"]);
                        o_GENM_PISTA_DISTANCIA.DESC_SUPERFICIE = DataUtil.NullString(dr["DESC_SUPERFICIE"]);
                        o_GENM_PISTA_DISTANCIA.DESC_RESISTENCIA = DataUtil.NullString(dr["DESC_RESISTENCIA"]);

                        l_GEND_CALLE_AERODROMO.Add(o_GENM_PISTA_DISTANCIA);
                    }

                    cn.Close();
                    return l_GEND_CALLE_AERODROMO;
                }
            }
        }

        public List<T_GEND_LUZ_APROX_AERODROMO> PRD_SELECT_LUZ_APROX_AEROD(string XAERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_SELECT_LUZ_APROX_AEROD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Luz_Aprox", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_LUZ_APROX_AERODROMO> l_GEND_LUZ_APROX_AERODROMO = new List<T_GEND_LUZ_APROX_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_LUZ_APROX_AERODROMO o_GEND_LUZ_APROX_AERODROMO = new T_GEND_LUZ_APROX_AERODROMO();
                        o_GEND_LUZ_APROX_AERODROMO.XID_LUZ_APROX_AERODROMO = CShrapEncryption.EncryptString(dr["ID_LUZ_APROX_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_LUZ_APROX_AERODROMO.XID_AERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_RWY = DataUtil.NullString(dr["DESC_RWY"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_TIPO = DataUtil.NullString(dr["DESC_TIPO"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_COLOR = DataUtil.NullString(dr["DESC_COLOR"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_PAPI = DataUtil.NullString(dr["DESC_PAPI"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_LEN_LGT_TDZ = DataUtil.NullString(dr["DESC_LEN_LGT_TDZ"]);
                        o_GEND_LUZ_APROX_AERODROMO.LONG_E_E = DataUtil.NullString(dr["LONG_E_E"]);
                        o_GEND_LUZ_APROX_AERODROMO.LONG_ORDE = DataUtil.NullString(dr["LONG_ORDE"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_COLOR_WBAR = DataUtil.NullString(dr["DESC_COLOR_WBAR"]);
                        o_GEND_LUZ_APROX_AERODROMO.DESC_LEN_SWY = DataUtil.NullString(dr["DESC_LEN_SWY"]);
                        o_GEND_LUZ_APROX_AERODROMO.OBSERVACION = DataUtil.NullString(dr["OBSERVACION"]);

                        l_GEND_LUZ_APROX_AERODROMO.Add(o_GEND_LUZ_APROX_AERODROMO);
                    }

                    cn.Close();
                    return l_GEND_LUZ_APROX_AERODROMO;
                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_LUZ_APROX_AEROD(T_MAE_AERODROMO o_TMAE_AERODROMO, XElement lLuzAprox, string tipo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REGULACION_PROMOCION.PRD_INSERT_LUZ_APROX_AEROD", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_AERODROMO.XAERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_AERODROMO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_AERODROMO.FEC_REG;
                    cmd.Parameters.Add("In_Xml_LuzAprox", OracleDbType.XmlType, ParameterDirection.Input).Value = lLuzAprox.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("XAERODROMO", o_TMAE_AERODROMO.XAERODROMO);

                    return result;

                }
            }
        }

        #endregion

        public List<T_MAE_AERODROMO> prd_listar_aerodromo_amb(string In_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_listar_aerodromo_amb", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Persona_Juridica);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO = new T_MAE_AERODROMO();                        
                        obj_TMAE_AERODROMO.XAERODROMO = DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]) + "^" + DataUtil.ObjectToStringTryParse(dr["DESC_DEPARTAMENTO"]);
                        obj_TMAE_AERODROMO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]) + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]); ;                        
                        l_TMAE_AERODROMO.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_TMAE_AERODROMO;

                }
            }
        }

        public T_MAE_AERODROMO prd_get_operador_aerodromo(string In_Aerodromo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_operador_aerodromo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(In_Aerodromo);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_AERODROMO obj_TMAE_AERODROMO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        obj_TMAE_AERODROMO.OACI = DataUtil.ObjectToStringTryParse(dr["OACI"]);
                        obj_TMAE_AERODROMO.DESC_OPERADOR = DataUtil.ObjectToStringTryParse(dr["DESC_OPERADOR"]);
                        obj_TMAE_AERODROMO.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        
                    }

                    cn.Close();
                    return obj_TMAE_AERODROMO;

                }
            }
        }

        /*Permite listar los designadores OACI a traves de web service*/
        public List<T_MAE_AERODROMO> Prd_Obtener_Lista_Designador_OACI_WCF(string tipoBusqueda)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_WEB_SERVICE.PRD_LISTA_DESIGNADOR_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Tipo_Busqueda", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(tipoBusqueda.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("OUT_CUR_DESIGNADOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_AERODROMO> l_TMAE_AERODROMO = new List<T_MAE_AERODROMO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO obj_TMAE_AERODROMO = new T_MAE_AERODROMO();
                        obj_TMAE_AERODROMO.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"].ToString().Trim());
                        obj_TMAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_AERODROMO.OACI = dr["OACI"].ToString().Trim();
                        obj_TMAE_AERODROMO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_TMAE_AERODROMO.Add(obj_TMAE_AERODROMO);
                    }

                    cn.Close();
                    return l_TMAE_AERODROMO;

                }
            }
        }

        public List<T_MAE_AERODROMO> prd_select_aeropuerto()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_aeropuerto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_T_Mae_Aerodromo.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        o_T_Mae_Aerodromo.DESC_IATA = DataUtil.ObjectToStringTryParse(dr["DESC_IATA"]);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }

        public List<T_MAE_AERODROMO> prd_get_aeropuerto_discusion(int Id_Temporada, int Id_Empresa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_aeropuerto_discusion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_OD"]);
                        o_T_Mae_Aerodromo.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }
        public List<T_MAE_AERODROMO> prd_get_aeropuerto_asig_slot(int Id_Temporada, int Id_Empresa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_aeropuerto_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Temporada;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_AERODROMO> T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO_OD"]);
                        o_T_Mae_Aerodromo.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }

                    cn.Close();
                    return T_Mae_Aerodromo;
                }
            }
        }
    }
}
