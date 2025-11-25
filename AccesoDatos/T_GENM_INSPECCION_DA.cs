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
    public class T_GENM_INSPECCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_Inspeccion(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_inspeccion", cn))
                {

                    

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_direccion_coord", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Fecha_inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_INICIO == null ? o_Genm_Inspeccion.XLUGAR_INICIO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_INICIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_FIN == null ? o_Genm_Inspeccion.XLUGAR_FIN : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_FIN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Satifactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_INSPECCION == null ? o_Genm_Inspeccion.XTIPO_INSPECCION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim().Equals(string.Empty) == true ? "0" : (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDEPARTAMENTO == null ? o_Genm_Inspeccion.XDEPARTAMENTO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPROVINCIA == null ? o_Genm_Inspeccion.XPROVINCIA : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDISTRITO == null ? o_Genm_Inspeccion.XDISTRITO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPAIS == null ? o_Genm_Inspeccion.XPAIS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPAIS, VariablesWeb.AuthKey);                    
                    //cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    if (Convert.ToInt32(o_Genm_Inspeccion.XID_COORDINACION_TECNICA) == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_CIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_CIUDAD, VariablesWeb.AuthKey);
                    }
                    else
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);                        
                    }
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Inspeccion.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_LUGAR == null ? o_Genm_Inspeccion.XTIPO_LUGAR : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XMATRICULA == null ? o_Genm_Inspeccion.XMATRICULA : o_Genm_Inspeccion.XMATRICULA;
                    cmd.Parameters.Add("In_Id_PlanVigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_DNI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.DNI == null ? o_Genm_Inspeccion.DNI : o_Genm_Inspeccion.DNI;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XINSPECTOR_REGISTRA == null ? "0" : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECTOR_REGISTRA, VariablesWeb.AuthKey);
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", CShrapEncryption.EncryptString(cmd.Parameters[25].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_inspeccion(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_direccion_coord", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Fecha_inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_INICIO == null ? o_Genm_Inspeccion.XLUGAR_INICIO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_INICIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_FIN == null ? o_Genm_Inspeccion.XLUGAR_FIN : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_FIN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Satifactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_INSPECCION == null ? o_Genm_Inspeccion.XTIPO_INSPECCION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim().Equals(string.Empty) == true ? "0" : (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDEPARTAMENTO == null ? o_Genm_Inspeccion.XDEPARTAMENTO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPROVINCIA == null ? o_Genm_Inspeccion.XPROVINCIA : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDISTRITO == null ? o_Genm_Inspeccion.XDISTRITO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPAIS == null ? o_Genm_Inspeccion.XPAIS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPAIS, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    if (Convert.ToInt32(o_Genm_Inspeccion.XID_COORDINACION_TECNICA) == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_CIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_CIUDAD, VariablesWeb.AuthKey);
                    }
                    else
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    }
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Inspeccion.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_LUGAR == null ? o_Genm_Inspeccion.XTIPO_LUGAR : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XMATRICULA == null ? o_Genm_Inspeccion.XMATRICULA : o_Genm_Inspeccion.XMATRICULA;

                    cmd.Parameters.Add("In_Id_PlanVigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS == null ? o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_DNI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.DNI == null ? o_Genm_Inspeccion.DNI : o_Genm_Inspeccion.DNI;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Genm_Inspeccion.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XINSPECTOR_REGISTRA == null ? "0" : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECTOR_REGISTRA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public string prd_dato_Id_Inspeccion(string Id_actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_Id_Inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_actividad, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string inspeccion = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        inspeccion = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return inspeccion;

                }
            }
        }

        public T_GENM_INSPECCION prd_detalle_Inspeccion(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_Inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION obj_Genm_Inspeccion = null;
                    T_GEND_ACTIVIDAD_DS obj_Gend_Actividad = null;
                    T_MAE_TIPO_LUGAR_DS obj_Mae_Tipo_Lugar = null;
                    T_MAE_AERODROMO obj_Mae_Aerodromo = null;
                    T_GENM_HELIPUERTO obj_Genm_Helipuerto = null;
                    T_GENM_DEPARTAMENTO obj_Genm_Departamento = null;
                    T_GENM_PROVINCIA obj_Genm_Provincia = null;
                    T_GENM_DISTRITO obj_Genm_Distrito = null;
                    T_GENM_PAIS obj_Genm_Pais = null;
                    T_GENM_CIUDAD obj_genm_Ciudad = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Inspeccion = new T_GENM_INSPECCION();
                        obj_Gend_Actividad = new T_GEND_ACTIVIDAD_DS();
                        obj_Mae_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        obj_Mae_Aerodromo = new T_MAE_AERODROMO();
                        obj_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        obj_Genm_Departamento = new T_GENM_DEPARTAMENTO();
                        obj_Genm_Provincia = new T_GENM_PROVINCIA();
                        obj_Genm_Distrito = new T_GENM_DISTRITO();
                        obj_Genm_Pais = new T_GENM_PAIS();
                        obj_genm_Ciudad = new T_GENM_CIUDAD();

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS = obj_Gend_Actividad;
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS = obj_Mae_Tipo_Lugar;
                        obj_Genm_Inspeccion.CT_MAE_AERODROMO = obj_Mae_Aerodromo;
                        obj_Genm_Inspeccion.CT_GENM_HELIPUERTO = obj_Genm_Helipuerto;
                        obj_Genm_Inspeccion.CT_GENM_DEPARTAMENTO = obj_Genm_Departamento;
                        obj_Genm_Inspeccion.CT_GENM_PROVINCIA = obj_Genm_Provincia;
                        obj_Genm_Inspeccion.CT_GENM_DISTRITO = obj_Genm_Distrito;
                        obj_Genm_Inspeccion.CT_GENM_PAIS = obj_Genm_Pais;
                        obj_Genm_Inspeccion.CT_GENM_CIUDAD = obj_genm_Ciudad;

                        obj_Genm_Inspeccion.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.FECHA_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INICIO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.FECHA_FIN = DataUtil.ObjectToDateTimeNull(dr["FECHA_FIN"]);
                        obj_Genm_Inspeccion.FECHA_INSPECCION = DateTime.Parse(dr["FECHA_INSPECCION"].ToString().Trim());
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_AERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_HELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString(), VariablesWeb.AuthKey);

                        switch (obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.ID_TIPO_LUGAR_DS)
                        {
                            case 883: //AERODROMO
                                obj_Genm_Inspeccion.CT_MAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_INICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                                obj_Genm_Inspeccion.CT_MAE_AERODROMO.XAERODROMO_FIN = CShrapEncryption.EncryptString(dr["ID_LUGAR_FIN"].ToString().Trim(), VariablesWeb.AuthKey); break;
                            case 901: //HELIPUERTO
                                obj_Genm_Inspeccion.CT_GENM_HELIPUERTO.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_LUGAR_INICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                                obj_Genm_Inspeccion.CT_GENM_HELIPUERTO.XHELIPUERTO_FIN = CShrapEncryption.EncryptString(dr["ID_LUGAR_FIN"].ToString().Trim(), VariablesWeb.AuthKey); break;
                            //case 902: o_Actividad.DESC_LUGAR = dr["DESC_DISTRITO"].ToString(); break;
                            //default: o_Actividad.DESC_LUGAR = string.Empty; break;
                        }

                        obj_Genm_Inspeccion.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString().Trim()));

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim() + ((DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]).Trim()));                        
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_DIRECCION = dr["DESC_DIRECCION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_COORDINACION = dr["DESC_COORDINACION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL_COMPLETA = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                        + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.AERODROMO_DESCRIPCION_COMPLETA = (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                                                                                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : ("HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_HELIPUERTO"]).Trim()))
                                                                                            : ("AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim());

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_DEPARTAMENTO.ID_DEPARTAMENTO = DataUtil.ObjectToInt32(dr["ID_DEPARTAMENTO"]);
                        obj_Genm_Inspeccion.XDEPARTAMENTO = DataUtil.ObjectToInt32(dr["ID_DEPARTAMENTO"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_PROVINCIA.XPROVINCIA = DataUtil.ObjectToInt32(dr["ID_PROVINCIA"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_DISTRITO.XDISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_PAIS.XPAIS = DataUtil.ObjectToInt32(dr["ID_PAIS"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_CIUDAD.XCIUDAD = DataUtil.ObjectToInt32(dr["ID_CIUDAD"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_Genm_Inspeccion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Inspeccion.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString().Trim()));
                        obj_Genm_Inspeccion.XFLG_VALIDAR = dr["FLG_VALIDAR"].ToString().Trim();
                        obj_Genm_Inspeccion.XMATRICULA = dr["ID_MATRICULA"].ToString().Trim();
                        obj_Genm_Inspeccion.DNI = dr["DNI"].ToString().Trim();
                        obj_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD = dr["TIPO_ACTIVIDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL_AVSEC = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESC_GIRO"].ToString() + ((dr["DES_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DES_HABILITACION"].ToString().Trim() : string.Empty);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.FLG_ASOCIADO = Convert.ToInt32(dr["FLG_ASOCIADO"].ToString());
                        obj_Genm_Inspeccion.DES_LUGAR_TRAMO = "CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.NOMBRE_INSPECTOR_REGISTRA = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Inspeccion.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_REG"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return obj_Genm_Inspeccion;
                }
            }
        }

        public List<T_GENM_DISCREPANCIA> prd_detalle_Discrepancias(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        o_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_ESTADO_DISC = dr["DESCRIPCION_ESTADO_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_CRIPTICIDAD = dr["DESCRIPCION_CRIPTICIDAD"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.XVALIDA_LEVANTAMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_LEVANTAMIENTO"]);
                        o_Genm_Discrepancia.XVALIDA_VENCIMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_FECHA"]);
                        o_Genm_Discrepancia.XVALIDA_DISCREPANCIA = DataUtil.ObjectToInt32(dr["VALIDA_DISCREPANCIA"]);
                        o_Genm_Discrepancia.XVALIDA_ESTADO = DataUtil.ObjectToInt32(dr["VALIDA_ESTADO"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_RESUMEN"].ToString();

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_orden_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    //CShrapEncryption.DecryptString(id_actividad, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Actividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;
                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_inspec_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_orden_inspec_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;
                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    result.Add("Id_actividad", CShrapEncryption.EncryptString(cmd.Parameters[21].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_orden_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Actividad.ID_AERODROMO);
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", CShrapEncryption.EncryptString(cmd.Parameters[21].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_orden_inspeccion_no_prog(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_orden_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[21].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_orde_inspec_no_prog_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_no_prog_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_CIUDAD, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[21].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public string prd_dato_desc_Giro(string id_giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_dato_desc_Giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(id_giro);
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string desc_giro = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        desc_giro = dr["DESCRIPCION"].ToString().Trim();

                    }

                    cn.Close();
                    return desc_giro;

                }
            }
        }
        public List<T_GEND_ACTIVIDAD_DS> prd_select_act_instor_base_ap(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XId_Coordinacion_Tecnica = "", string Id_Inspeccion_Base = "0")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_act_instor_base_ap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_DIRECCION_COORDINACION.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_ANO.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_PLAN_VIGILANCIA_DS.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;

                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XId_Coordinacion_Tecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Inspeccion_Base;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string valorTipoInspecciones = string.Join(", ", Enum.GetValues(typeof(Enum_Lista_Tipo_SMS))
                                                                                        .Cast<Enum_Lista_Tipo_SMS>()
                                                                                        .Select(v => ((int)v).ToString()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? ("INSPECCIÓN " + o_Actividad.DESC_TIPO_ACTIVIDAD + ": " + o_Actividad.NOMBRE_COMPLETO + " / " + o_Actividad.RAZON_SOCIAL) : o_Actividad.NOMBRE_COMPLETO) + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);                        
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.FLG_REPROGRAMADO = DataUtil.ObjectToInt32(dr["FLG_REPROGRAMADO"]);
                        o_Actividad.FLG_HABILITADO = DataUtil.ObjectToStringTryParse(dr["FLG_HABILITADO"]);
                        o_Actividad.FLG_LISTA_SMS = valorTipoInspecciones.Contains(o_Actividad.ID_TIPO_INSPECCION.ToString()) ? 1 : 0;

                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }
        /**/
        //public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ins_ap_ae(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ins_ap_ae(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_ins_ap_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_DIRECCION_COORDINACION.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_ANO.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_PLAN_VIGILANCIA_DS.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.StringReturnCero(ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.StringReturnCero(ID_HELIPUERTO); 

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string valorTipoInspecciones = string.Join(", ", Enum.GetValues(typeof(Enum_Lista_Tipo_SMS))
                                                                                        .Cast<Enum_Lista_Tipo_SMS>()
                                                                                        .Select(v => ((int)v).ToString()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? ("INSPECCIÓN " + o_Actividad.DESC_TIPO_ACTIVIDAD + ": " + o_Actividad.NOMBRE_COMPLETO + " / " + o_Actividad.RAZON_SOCIAL) : o_Actividad.NOMBRE_COMPLETO) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);                        
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.FLG_HABILITADO = DataUtil.ObjectToStringTryParse(dr["FLG_HABILITADO"]);
                        o_Actividad.FLG_LISTA_SMS = valorTipoInspecciones.Contains(o_Actividad.ID_TIPO_INSPECCION.ToString()) ? 1 : 0;

                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_activi_insp_avse_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCIUDAD = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_activi_insp_avse_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? ("INSPECCIÓN " + o_Actividad.DESC_TIPO_ACTIVIDAD + ": " + o_Actividad.NOMBRE_COMPLETO + " / " + o_Actividad.RAZON_SOCIAL) : o_Actividad.NOMBRE_COMPLETO)
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);                        
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        o_Actividad.FLG_HABILITADO = DataUtil.ObjectToStringTryParse(dr["FLG_HABILITADO"]);

                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        /**/
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aprob(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_instor_ap", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_DIRECCION_COORDINACION.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_ANO.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_PLAN_VIGILANCIA_DS.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string valorTipoInspecciones = string.Join(", ", Enum.GetValues(typeof(Enum_Lista_Tipo_SMS))
                                                                                        .Cast<Enum_Lista_Tipo_SMS>()
                                                                                        .Select(v => ((int)v).ToString()));

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 921 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 922 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 923) ? ("INSPECCIÓN " + o_Actividad.DESC_TIPO_ACTIVIDAD + ": " + o_Actividad.NOMBRE_COMPLETO + " / " + o_Actividad.RAZON_SOCIAL) : o_Actividad.NOMBRE_COMPLETO) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.FLG_HABILITADO = DataUtil.ObjectToStringTryParse(dr["FLG_HABILITADO"]);
                        o_Actividad.FLG_LISTA_SMS = valorTipoInspecciones.Contains(o_Actividad.ID_TIPO_INSPECCION.ToString()) ? 1 : 0;
                        //o_Actividad.FLG_ACCESO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_ACCESO"]));

                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_flg_validar(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_flg_validar", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Validar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_VALIDAR).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[3].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_flg_validar_Base(T_GENM_INSPECCION o_Genm_Inspeccion, string inspeccion_base)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_flg_validar_Base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Validar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_VALIDAR).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspeccion_base", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(inspeccion_base, VariablesWeb.AuthKey);


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public string prd_get_inspeccion_base(string XID_INSPECCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_get_inspeccion_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string inspeccion_base = " ";

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        inspeccion_base = CShrapEncryption.EncryptString(dr["ID_INSPECCION_BASE"].ToString().Trim(), VariablesWeb.AuthKey);

                    }

                    cn.Close();
                    return inspeccion_base;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_hist_plan_vigi_DS(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_hist_plan_vigi_DS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGI_ANUAL_DS;
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector_Ant", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR_OTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_TIPO_INSPECTOR_DS.Trim(), VariablesWeb.AuthKey));
                    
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

        public Dictionary<string, object> prd_inserta_hist_pvigi_base_DS(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_hist_pvigi_base_DS", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGI_ANUAL_DS;
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector_Ant", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR_OTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_TIPO_INSPECTOR_DS.Trim(), VariablesWeb.AuthKey));
                    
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

        public Dictionary<string, object> prd_inserta_hist_pvi_bas_comp(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_hist_pvi_bas_comp", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PLAN_VIGI_ANUAL_DS;
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector_Ant", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR_OTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_TIPO_INSPECTOR_DS.Trim(), VariablesWeb.AuthKey));
                    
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

        public Dictionary<string, object> prd_update_baja_inspector(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_update_baja_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Genm_Inspeccion.XDIRECCION_COORDINACION.Trim());                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.X_INSPECTOR_OTRO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspector_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_TIPO_INSPECTOR_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_eliminar_inspeccion(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_eliminar_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fech_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_INSPECCION> prd_select_lista_inspeccion(string txtPersona_Juridica, string txtMes, string txtAnio, int txtCoordinacionTecnica, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_lista_inspeccion", cn))
                {
                    string CB_MES = txtMes.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtMes.ToString().Trim(), VariablesWeb.AuthKey);
                    string CB_ANO = txtAnio.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtAnio.ToString().Trim(), VariablesWeb.AuthKey);
                    string PERS_JURID = txtPersona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(txtPersona_Juridica.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_MES);
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CB_ANO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PERS_JURID);
                    cmd.Parameters.Add("Out_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(txtCoordinacionTecnica);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION> l_T_GENM_INSPECCION = new List<T_GENM_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION o_INSPECCION = new T_GENM_INSPECCION();
                        o_INSPECCION.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XID_MES = CShrapEncryption.EncryptString(dr["ID_MES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XID_ANIO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.DES_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_INSPECCION.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_INSPECCION.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_INSPECCION.DES_TIPO_INSPECCION = dr["DES_TIPO_INSPECCION"].ToString().Trim();
                        o_INSPECCION.XTIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        o_INSPECCION.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString().Trim());
                        o_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_T_GENM_INSPECCION.Add(o_INSPECCION);
                    }

                    cn.Close();
                    return l_T_GENM_INSPECCION;
                }
            }
        }

        public List<T_GENM_INSPECCION> prd_sel_lista_det_inspeccion(string txtPersona_Juridica, string txtMes, string txtAnio, string txtTipoInspeccion, string objDireccionCoordinacion, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_lista_det_inspeccion", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtPersona_Juridica.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtMes.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtAnio.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtTipoInspeccion.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(objDireccionCoordinacion);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION> l_T_GENM_INSPECCION = new List<T_GENM_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION o_INSPECCION = new T_GENM_INSPECCION();

                        o_INSPECCION.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XTIPO_ACTIVIDAD_DS = dr["DES_TIPO_ACTIVIDAD"].ToString().Trim();
                        o_INSPECCION.XGIRO = dr["DESCRIPCION_GIRO"].ToString().Trim();
                        o_INSPECCION.XAERODROMO = dr["DES_AERODROMO"].ToString().Trim();
                        o_INSPECCION.XCIUDAD = dr["DES_CIUDAD_AVSEC"].ToString().Trim();
                        o_INSPECCION.DES_OACI_NAV = dr["DES_OACI_NAV_AER"].ToString().Trim();
                        o_INSPECCION.DES_AER_NAV = dr["DES_AERODROMO_NAV_AER"].ToString().Trim();
                        o_INSPECCION.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"].ToString().Trim());
                        o_INSPECCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());
                        l_T_GENM_INSPECCION.Add(o_INSPECCION);
                    }

                    cn.Close();
                    return l_T_GENM_INSPECCION;
                }
            }
        }

        public List<T_GENM_INSPECCION> prd_detalle_tipo_inspeccion(string In_Tipo_Actividad_DS, string In_Ciudad, string In_Persona_Juridica, string In_Giro, string In_Habilitacion, string In_Inspector, string In_Ano, string In_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_detalle_tipo_inspeccion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Tipo_Actividad_DS.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Ciudad.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Persona_Juridica.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Giro.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Habilitacion.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Inspector.Trim());
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Ano.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Mes.Trim());
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION> l_T_GENM_INSPECCION = new List<T_GENM_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION o_INSPECCION = new T_GENM_INSPECCION();

                        o_INSPECCION.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.DES_TIPO_INSPECCION = dr["DES_TIP_INSPECCION"].ToString().Trim();
                        o_INSPECCION.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"].ToString().Trim());
                        o_INSPECCION.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"].ToString().Trim());
                        o_INSPECCION.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_INSPECCION.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        l_T_GENM_INSPECCION.Add(o_INSPECCION);
                    }

                    cn.Close();
                    return l_T_GENM_INSPECCION;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_flg_valid_avs(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_actualiza_flg_valid_avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_INSP_AVSEC;
                    cmd.Parameters.Add("In_Flg_Validar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_VALIDAR).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public bool prd_get_inspeccion_levantada(string In_Id_Actividad_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_get_inspeccion_levantada", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Actividad_DS.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Var_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    bool aleatorio = Convert.ToBoolean(DataUtil.ObjectToInt32(cmd.Parameters[1].Value.ToString().Trim()));

                    cn.Close();
                    return aleatorio;

                }
            }
        }

        public List<T_GENM_DISCREPANCIA> prd_det_discrepancia_avsec(string In_Oficio_Inspeccion, string In_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_det_discrepancia_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Oficio_Inspeccion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Tipo_Inspeccion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        o_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_ESTADO_DISC = dr["DESCRIPCION_ESTADO_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_CRIPTICIDAD = dr["DESCRIPCION_CRIPTICIDAD"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.XVALIDA_LEVANTAMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_LEVANTAMIENTO"]);
                        o_Genm_Discrepancia.XVALIDA_VENCIMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_FECHA"]);
                        o_Genm_Discrepancia.XVALIDA_DISCREPANCIA = DataUtil.ObjectToInt32(dr["VALIDA_DISCREPANCIA"]);
                        o_Genm_Discrepancia.XVALIDA_ESTADO = DataUtil.ObjectToInt32(dr["VALIDA_ESTADO"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_RESUMEN"].ToString();

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_insp_airope(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_insp_airope", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;                    
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FECHA_FIN;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XDISTRITO;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[22].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_inspeccion_total(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_inspeccion_total", cn))
                {



                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_direccion_coord", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Fecha_inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_INICIO == null ? o_Genm_Inspeccion.XLUGAR_INICIO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_INICIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_FIN == null ? o_Genm_Inspeccion.XLUGAR_FIN : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_FIN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Satifactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_INSPECCION == null ? o_Genm_Inspeccion.XTIPO_INSPECCION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim().Equals(string.Empty) == true ? "0" : (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDEPARTAMENTO == null ? o_Genm_Inspeccion.XDEPARTAMENTO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPROVINCIA == null ? o_Genm_Inspeccion.XPROVINCIA : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDISTRITO == null ? o_Genm_Inspeccion.XDISTRITO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPAIS == null ? o_Genm_Inspeccion.XPAIS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPAIS, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    if (Convert.ToInt32(o_Genm_Inspeccion.XID_COORDINACION_TECNICA) == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_CIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_CIUDAD, VariablesWeb.AuthKey);
                    }
                    else
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    }
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Inspeccion.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_LUGAR == null ? o_Genm_Inspeccion.XTIPO_LUGAR : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XMATRICULA == null ? o_Genm_Inspeccion.XMATRICULA : o_Genm_Inspeccion.XMATRICULA;
                    cmd.Parameters.Add("In_Id_PlanVigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_DNI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.DNI == null ? o_Genm_Inspeccion.DNI : o_Genm_Inspeccion.DNI;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECTOR_REGISTRA.Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Id_Inspeccion", CShrapEncryption.EncryptString(cmd.Parameters[25].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_inspeccion_total(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_inspeccion_total", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tipo_actividad_ds", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_direccion_coord", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_FIN;
                    cmd.Parameters.Add("In_Fecha_inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_INICIO == null ? o_Genm_Inspeccion.XLUGAR_INICIO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_INICIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_FIN == null ? o_Genm_Inspeccion.XLUGAR_FIN : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_FIN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Satifactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_INSPECCION == null ? o_Genm_Inspeccion.XTIPO_INSPECCION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim().Equals(string.Empty) == true ? "0" : (o_Genm_Inspeccion.XHABILITACION == null ? o_Genm_Inspeccion.XHABILITACION : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XHABILITACION, VariablesWeb.AuthKey)).Trim();
                    cmd.Parameters.Add("In_Id_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDEPARTAMENTO == null ? o_Genm_Inspeccion.XDEPARTAMENTO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPROVINCIA == null ? o_Genm_Inspeccion.XPROVINCIA : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDISTRITO == null ? o_Genm_Inspeccion.XDISTRITO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPAIS == null ? o_Genm_Inspeccion.XPAIS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPAIS, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    if (Convert.ToInt32(o_Genm_Inspeccion.XID_COORDINACION_TECNICA) == (int)UtilFactoria.EnumCoordinacionTecnica.AVSEC)
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_CIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_CIUDAD, VariablesWeb.AuthKey);
                    }
                    else
                    {
                        cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    }
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Inspeccion.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_LUGAR == null ? o_Genm_Inspeccion.XTIPO_LUGAR : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XMATRICULA == null ? o_Genm_Inspeccion.XMATRICULA : o_Genm_Inspeccion.XMATRICULA;

                    cmd.Parameters.Add("In_Id_PlanVigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS == null ? o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_DNI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.DNI == null ? o_Genm_Inspeccion.DNI : o_Genm_Inspeccion.DNI;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Genm_Inspeccion.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspector_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECTOR_REGISTRA.Trim(), VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_INSPECCION> prd_det_inspeccion_avsec(T_GENM_INSPECCION oInspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_det_inspeccion_avsec", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XTIPO_ACTIVIDAD_DS.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XID_CIUDAD.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XPERSONA_JURIDICA.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XGIRO.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XHABILITACION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(oInspeccion.INSPECTOR_PROGRAMA.Trim());
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(oInspeccion.XID_ANIO.Trim());
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(oInspeccion.XID_MES.Trim());
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(oInspeccion.XINSPECCION.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECCION> l_T_GENM_INSPECCION = new List<T_GENM_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECCION o_INSPECCION = new T_GENM_INSPECCION();

                        o_INSPECCION.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.XACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_INSPECCION.DES_TIPO_INSPECCION = dr["DES_TIP_INSPECCION"].ToString().Trim();
                        o_INSPECCION.ID_INSPECCION = Convert.ToInt32(dr["ID_INSPECCION"].ToString().Trim());
                        o_INSPECCION.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"].ToString().Trim());
                        o_INSPECCION.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_INSPECCION.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_INSPECCION.FLG_ASOCIADO = Convert.ToInt32(dr["FLG_ASOCIADO"].ToString().Trim());
                        l_T_GENM_INSPECCION.Add(o_INSPECCION);
                    }

                    cn.Close();
                    return l_T_GENM_INSPECCION;
                }
            }
        }

        public List<T_GENM_DISCREPANCIA> prd_get_insp_reitera_avsec(string In_Inspeccion, string In_Tipo_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_insp_reitera_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Inspeccion.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Tipo_Inspeccion.Trim());
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        o_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_ESTADO_DISC = dr["DESCRIPCION_ESTADO_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_CRIPTICIDAD = dr["DESCRIPCION_CRIPTICIDAD"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.XVALIDA_LEVANTAMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_LEVANTAMIENTO"]);
                        o_Genm_Discrepancia.XVALIDA_VENCIMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_FECHA"]);
                        o_Genm_Discrepancia.XVALIDA_DISCREPANCIA = DataUtil.ObjectToInt32(dr["VALIDA_DISCREPANCIA"]);
                        o_Genm_Discrepancia.XVALIDA_ESTADO = DataUtil.ObjectToInt32(dr["VALIDA_ESTADO"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_RESUMEN"].ToString();

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public List<T_GENM_DISCREPANCIA> prd_det_discrepancia_lista_dsa(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_det_discrepancia_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        o_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ESTADO_DISCREPANCIA_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREP_CRI_COORDI_DS = CShrapEncryption.EncryptString(dr["ID_DISCREP_CRI_COORDI_DS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString();
                        o_Genm_Discrepancia.DOCUMENTO_SUSTENTO = dr["DOCUMENTO_SUSTENTO"].ToString();
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_ESTADO_DISC = dr["DESCRIPCION_ESTADO_DISC"].ToString();
                        o_Genm_Discrepancia.DESCRIPCION_CRIPTICIDAD = dr["DESCRIPCION_CRIPTICIDAD"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.XVALIDA_LEVANTAMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_LEVANTAMIENTO"]);
                        o_Genm_Discrepancia.XVALIDA_VENCIMIENTO = DataUtil.ObjectToInt32(dr["VALIDA_FECHA"]);
                        o_Genm_Discrepancia.XVALIDA_DISCREPANCIA = DataUtil.ObjectToInt32(dr["VALIDA_DISCREPANCIA"]);
                        o_Genm_Discrepancia.XVALIDA_ESTADO = DataUtil.ObjectToInt32(dr["VALIDA_ESTADO"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_RESUMEN"].ToString();
                        o_Genm_Discrepancia.XID_INSPECCION_LISTA_DSA = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]).ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public Dictionary<string, object> prd_update_flg_valid_avs(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_update_flg_valid_avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XID_INSP_AVSEC;
                    cmd.Parameters.Add("In_Flg_Validar", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_VALIDAR).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public string prd_valida_lista(int In_Id_Tipo_Inspeccion, int In_Id_Mes, int In_Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_valida_lv", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Valida", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Tipo_Inspeccion;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Mes;
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_CT;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    string result = cmd.Parameters[0].Value.ToString().Trim();
                    
                    return result;

                }
            }
        }

        public List<T_GENM_DISCREPANCIA> prd_detalle_observacion(string inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_observacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(inspeccion, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Discrepancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISCREPANCIA> l_Genm_Discrepancia = new List<T_GENM_DISCREPANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISCREPANCIA o_Genm_Discrepancia = new T_GENM_DISCREPANCIA();
                        o_Genm_Discrepancia.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.XDISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Discrepancia.OBSERVACION_DISC = dr["OBSERVACION_DISC"].ToString();
                        o_Genm_Discrepancia.ORDEN = DataUtil.ObjectToInt32(dr["ORDEN"]);
                        o_Genm_Discrepancia.OBSERVACION_RESUMEN = dr["OBSERVACION_RESUMEN"].ToString();

                        l_Genm_Discrepancia.Add(o_Genm_Discrepancia);
                    }

                    cn.Close();
                    return l_Genm_Discrepancia;
                }
            }
        }

        public T_GENM_INSPECCION prd_det_complementaria(string XID_ACTIVIDAD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_det_complementaria", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_ACTIVIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_INSPECCION obj_Genm_Inspeccion = null;
                    T_GEND_ACTIVIDAD_DS obj_Gend_Actividad = null;
                    T_MAE_TIPO_LUGAR_DS obj_Mae_Tipo_Lugar = null;
                    T_MAE_AERODROMO obj_Mae_Aerodromo = null;
                    T_GENM_HELIPUERTO obj_Genm_Helipuerto = null;
                    T_GENM_DEPARTAMENTO obj_Genm_Departamento = null;
                    T_GENM_PROVINCIA obj_Genm_Provincia = null;
                    T_GENM_DISTRITO obj_Genm_Distrito = null;
                    T_GENM_PAIS obj_Genm_Pais = null;
                    T_GENM_CIUDAD obj_genm_Ciudad = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Inspeccion = new T_GENM_INSPECCION();
                        obj_Gend_Actividad = new T_GEND_ACTIVIDAD_DS();
                        obj_Mae_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        obj_Mae_Aerodromo = new T_MAE_AERODROMO();
                        obj_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        obj_Genm_Departamento = new T_GENM_DEPARTAMENTO();
                        obj_Genm_Provincia = new T_GENM_PROVINCIA();
                        obj_Genm_Distrito = new T_GENM_DISTRITO();
                        obj_Genm_Pais = new T_GENM_PAIS();
                        obj_genm_Ciudad = new T_GENM_CIUDAD();

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS = obj_Gend_Actividad;
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS = obj_Mae_Tipo_Lugar;
                        obj_Genm_Inspeccion.CT_MAE_AERODROMO = obj_Mae_Aerodromo;
                        obj_Genm_Inspeccion.CT_GENM_HELIPUERTO = obj_Genm_Helipuerto;
                        obj_Genm_Inspeccion.CT_GENM_DEPARTAMENTO = obj_Genm_Departamento;
                        obj_Genm_Inspeccion.CT_GENM_PROVINCIA = obj_Genm_Provincia;
                        obj_Genm_Inspeccion.CT_GENM_DISTRITO = obj_Genm_Distrito;
                        obj_Genm_Inspeccion.CT_GENM_PAIS = obj_Genm_Pais;
                        obj_Genm_Inspeccion.CT_GENM_CIUDAD = obj_genm_Ciudad;

                        obj_Genm_Inspeccion.XINSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.FECHA_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INICIO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.FECHA_FIN = DataUtil.ObjectToDateTimeNull(dr["FECHA_FIN"]);
                        obj_Genm_Inspeccion.FECHA_INSPECCION = DateTime.Parse(dr["FECHA_INSPECCION"].ToString().Trim());
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_LUGAR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_AERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_HELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString(), VariablesWeb.AuthKey);

                        switch (obj_Genm_Inspeccion.CT_MAE_TIPO_LUEGAR_DS.ID_TIPO_LUGAR_DS)
                        {
                            case 883: //AERODROMO
                                obj_Genm_Inspeccion.CT_MAE_AERODROMO.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_LUGAR_INICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                                obj_Genm_Inspeccion.CT_MAE_AERODROMO.XAERODROMO_FIN = CShrapEncryption.EncryptString(dr["ID_LUGAR_FIN"].ToString().Trim(), VariablesWeb.AuthKey); break;
                            case 901: //HELIPUERTO
                                obj_Genm_Inspeccion.CT_GENM_HELIPUERTO.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_LUGAR_INICIO"].ToString().Trim(), VariablesWeb.AuthKey);
                                obj_Genm_Inspeccion.CT_GENM_HELIPUERTO.XHELIPUERTO_FIN = CShrapEncryption.EncryptString(dr["ID_LUGAR_FIN"].ToString().Trim(), VariablesWeb.AuthKey); break;
                                //case 902: o_Actividad.DESC_LUGAR = dr["DESC_DISTRITO"].ToString(); break;
                                //default: o_Actividad.DESC_LUGAR = string.Empty; break;
                        }

                        obj_Genm_Inspeccion.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString().Trim()));

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim() + ((DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DESC_HABILITACION"]).Trim()));
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_DIRECCION = dr["DESC_DIRECCION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_COORDINACION = dr["DESC_COORDINACION"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL_COMPLETA = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                        + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.AERODROMO_DESCRIPCION_COMPLETA = (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                                                                                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : ("HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_HELIPUERTO"]).Trim()))
                                                                                            : ("AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim());

                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_DEPARTAMENTO.ID_DEPARTAMENTO = DataUtil.ObjectToInt32(dr["ID_DEPARTAMENTO"]);
                        obj_Genm_Inspeccion.XDEPARTAMENTO = DataUtil.ObjectToInt32(dr["ID_DEPARTAMENTO"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_PROVINCIA.XPROVINCIA = DataUtil.ObjectToInt32(dr["ID_PROVINCIA"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_DISTRITO.XDISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_PAIS.XPAIS = DataUtil.ObjectToInt32(dr["ID_PAIS"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_CIUDAD.XCIUDAD = DataUtil.ObjectToInt32(dr["ID_CIUDAD"]) == 0 ? null : CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.OBSERVACION = dr["OBSERVACION"].ToString().Trim();
                        obj_Genm_Inspeccion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Inspeccion.FLG_SATISFACTORIA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SATISFACTORIA"].ToString().Trim()));
                        obj_Genm_Inspeccion.XFLG_VALIDAR = dr["FLG_VALIDAR"].ToString().Trim();
                        obj_Genm_Inspeccion.XMATRICULA = dr["ID_MATRICULA"].ToString().Trim();
                        obj_Genm_Inspeccion.DNI = dr["DNI"].ToString().Trim();
                        obj_Genm_Inspeccion.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD = dr["TIPO_ACTIVIDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL_AVSEC = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESC_GIRO"].ToString() + ((dr["DES_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DES_HABILITACION"].ToString().Trim() : string.Empty);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.FLG_ASOCIADO = Convert.ToInt32(dr["FLG_ASOCIADO"].ToString());
                        obj_Genm_Inspeccion.DES_LUGAR_TRAMO = "CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        obj_Genm_Inspeccion.NOMBRE_INSPECTOR_REGISTRA = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Inspeccion.XINSPECTOR_REGISTRA = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_REG"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.DESC_ANO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        obj_Genm_Inspeccion.CT_GENM_ACTIVIDAD_DS.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        obj_Genm_Inspeccion.ID_COORDINACION_TECNICA = DataUtil.ObjectToInt32(dr["ID_COORDINACION_TECNICA"]);
                    }

                    cn.Close();
                    return obj_Genm_Inspeccion;
                }
            }
        }

        public Dictionary<string, object> prd_update_complementaria(T_GENM_INSPECCION o_Genm_Inspeccion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_update_complementaria", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inspeccion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FECHA_INSPECCION;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspeccion.XINSPECTOR_REGISTRA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Inspeccion.OBSERVACION);
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XTIPO_LUGAR == null ? o_Genm_Inspeccion.XTIPO_LUGAR : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XTIPO_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDISTRITO == null ? o_Genm_Inspeccion.XDISTRITO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Inicio", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_INICIO == null ? o_Genm_Inspeccion.XLUGAR_INICIO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_INICIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar_Fin", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XLUGAR_FIN == null ? o_Genm_Inspeccion.XLUGAR_FIN : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XLUGAR_FIN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Satifactoria", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Inspeccion.FLG_SATISFACTORIA).ToString();
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XDEPARTAMENTO == null ? o_Genm_Inspeccion.XDEPARTAMENTO : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XDEPARTAMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPROVINCIA == null ? o_Genm_Inspeccion.XPROVINCIA : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPROVINCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XPAIS == null ? o_Genm_Inspeccion.XPAIS : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XPAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Matricula", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XMATRICULA == null ? o_Genm_Inspeccion.XMATRICULA : o_Genm_Inspeccion.XMATRICULA;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.XCIUDAD == null ? o_Genm_Inspeccion.XCIUDAD : CShrapEncryption.DecryptString(o_Genm_Inspeccion.XCIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspeccion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspeccion.FEC_ACT;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
