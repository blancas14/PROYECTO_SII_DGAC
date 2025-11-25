using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_OPERADOR_DRONES_DA : BaseConexion
    {
        public List<T_GENM_OPERADOR_DRONES> prd_sel_pag_Operador_Drones(string Nombres, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_Oper_Drones", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Nombres.Equals(string.Empty) == true ? "0" : Nombres.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Drones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OPERADOR_DRONES> l_GENM_OPERADOR_DRONES = new List<T_GENM_OPERADOR_DRONES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OPERADOR_DRONES o_TGENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES();
                        o_TGENM_OPERADOR_DRONES.ID_OPERADOR_DRONES = Convert.ToInt32(dr["ID_OPERADOR_DRONES"].ToString().Trim());
                        o_TGENM_OPERADOR_DRONES.XID_OPERADOR_DRONES = CShrapEncryption.EncryptString(dr["ID_OPERADOR_DRONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OPERADOR_DRONES.NOMBRE_OPERADOR = dr["NOMBRE_OPERADOR"].ToString().Trim();
                        o_TGENM_OPERADOR_DRONES.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_OPERADOR_DRONES.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        //o_TGENM_OPERADOR_DRONES.NUMERO_ACREDITACION = dr["NUMERO_ACREDITACION"].ToString().Trim();
                        o_TGENM_OPERADOR_DRONES.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_OPERADOR_DRONES.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_OPERADOR_DRONES.Add(o_TGENM_OPERADOR_DRONES);
                    }

                    cn.Close();
                    return l_GENM_OPERADOR_DRONES;
                }
            }
        }

        public T_GENM_OPERADOR_DRONES prd_det_operador_drone(T_GENM_OPERADOR_DRONES o_TGENM_OPERADOR_DRONE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_operador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_operador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_OPERADOR_DRONE.XID_OPERADOR_DRONES.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Operador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_OPERADOR_DRONES obj_TGENM_OPERADOR_DRONE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_OPERADOR_DRONE = new T_GENM_OPERADOR_DRONES();
                        obj_TGENM_OPERADOR_DRONE.ID_OPERADOR_DRONES = 0;
                        obj_TGENM_OPERADOR_DRONE.NOMBRE_OPERADOR = dr["FULLNAME_OPERADOR"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.XID_OPERADOR_DRONES = CShrapEncryption.EncryptString(dr["ID_OPERADOR_DRONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OPERADOR_DRONE.XTIPODOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OPERADOR_DRONE.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.FECHA_NACIMIENTO = DataUtil.ObjectToDateTimeNull(dr["FECHA_NACIMIENTO"]);
                        obj_TGENM_OPERADOR_DRONE.XID_NACIONALIDAD = dr["ID_NACIONALIDAD"].ToString().Trim() == "" ? null : CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_OPERADOR_DRONE.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.PROFESION_OCUPACION = dr["PROFESION_OCUPACION"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.FECHA_APENDICE_B = DataUtil.ObjectToDateTimeNull(dr["FECHA_APENDICE_B"]);
                        obj_TGENM_OPERADOR_DRONE.MODELORPAS = dr["MODELORPAS"].ToString().Trim();

                        obj_TGENM_OPERADOR_DRONE.DEPARTAMENTO = dr["DEPARTAMENTO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.PROVINCIA = dr["PROVINCIA"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.DISTRITO = dr["DISTRITO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.CORREO = dr["CORREO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.TELEFONO = dr["TELEFONO"].ToString().Trim();


                        obj_TGENM_OPERADOR_DRONE.INSTRUCTOR_NOMBRE = dr["INSTRUCTOR_NOMBRE"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.INSTRUCTOR_ACREDITACION = dr["INSTRUCTOR_ACREDITACION"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.FECHA_INSTRUCTOR_ACRED = DataUtil.ObjectToDateTimeNull(dr["FECHA_INSTRUCTOR_ACRED"]);

                        obj_TGENM_OPERADOR_DRONE.AEROCLUB_NOMBRE = dr["AEROCLUB_NOMBRE"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.AEROCLUB_DEPARTAMENTO = dr["AEROCLUB_DEPARTAMENTO"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.AEROCLUB_PROVINCIA = dr["AEROCLUB_PROVINCIA"].ToString().Trim();
                        obj_TGENM_OPERADOR_DRONE.AEROCLUB_DISTRITO = dr["AEROCLUB_DISTRITO"].ToString().Trim();


                        obj_TGENM_OPERADOR_DRONE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_OPERADOR_DRONE;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Operador(T_GENM_OPERADOR_DRONES o_Operadpor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actualiza_Operador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Operador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Operadpor.XID_OPERADOR_DRONES, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Operadpor.XTIPODOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_numero_documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.NUMERO_DOCUMENTO);
                    
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNullVacio(DataUtil.DateToStrDMY(o_Operadpor.FECHA_NACIMIENTO));
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Operadpor.XID_NACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.NOMBRE_OPERADOR);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DIRECCION);
                    
                    cmd.Parameters.Add("In_Fecha_Apendice_B", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FECHA_APENDICE_B;
                    cmd.Parameters.Add("In_Profesion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.PROFESION_OCUPACION);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DEPARTAMENTO);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.PROVINCIA);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DISTRITO);
                    cmd.Parameters.Add("In_Modelo_Rpas", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.MODELORPAS);
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.CORREO);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.TELEFONO);
    
                    cmd.Parameters.Add("In_Instrutor_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.INSTRUCTOR_NOMBRE);
                    cmd.Parameters.Add("In_Instructor_Acreditacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.INSTRUCTOR_ACREDITACION);
                    cmd.Parameters.Add("In_Fecha_Instruc_Acred", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FECHA_INSTRUCTOR_ACRED;
    
                    cmd.Parameters.Add("In_Aeroclub_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_NOMBRE);
                    cmd.Parameters.Add("In_Aeroclub_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_DEPARTAMENTO);
                    cmd.Parameters.Add("In_Aeroclub_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_PROVINCIA);
                    cmd.Parameters.Add("In_Aeroclub_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_DISTRITO);
                    
                    //cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Operadpor.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Operadpor.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[24].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[25].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_Operador(T_GENM_OPERADOR_DRONES o_Operadpor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_Operador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Operadpor.XTIPODOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_numero_documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNullVacio(DataUtil.DateToStrDMY(o_Operadpor.FECHA_NACIMIENTO)); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Operadpor.XID_NACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombre_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.NOMBRE_OPERADOR);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DIRECCION);
                    cmd.Parameters.Add("In_Fecha_Apendice_B", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FECHA_APENDICE_B;
                    cmd.Parameters.Add("In_Profesion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.PROFESION_OCUPACION);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DEPARTAMENTO);
                    cmd.Parameters.Add("In_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.PROVINCIA);
                    cmd.Parameters.Add("In_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.DISTRITO);
                    cmd.Parameters.Add("In_Modelo_Rpas", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.MODELORPAS);
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.CORREO);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.TELEFONO);
                    cmd.Parameters.Add("In_Instrutor_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.INSTRUCTOR_NOMBRE);
                    cmd.Parameters.Add("In_Instructor_Acreditacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.INSTRUCTOR_ACREDITACION);
                    cmd.Parameters.Add("In_Fecha_Instruc_Acred", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FECHA_INSTRUCTOR_ACRED;
                    cmd.Parameters.Add("In_Aeroclub_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_NOMBRE);
                    cmd.Parameters.Add("In_Aeroclub_Departamento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_DEPARTAMENTO);
                    cmd.Parameters.Add("In_Aeroclub_Provincia", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_PROVINCIA);
                    cmd.Parameters.Add("In_Aeroclub_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Operadpor.AEROCLUB_DISTRITO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Operadpor.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Operadpor.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Operadpor.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[24].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[25].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_ACREDITACION_DRONES> prd_sel_pag_Acreditacion_Drones(string Nombres, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_sel_pag_Acred_Drones", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = Nombres.Equals(string.Empty) == true ? "0" : Nombres.ToUpper();
                    cmd.Parameters.Add("Out_Cur_Drones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ACREDITACION_DRONES> l_GENM_ACREDITACION_DRONES = new List<T_GENM_ACREDITACION_DRONES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ACREDITACION_DRONES o_TGENM_ACREDITACION_DRONES = new T_GENM_ACREDITACION_DRONES();
                        o_TGENM_ACREDITACION_DRONES.ID_OPERADOR_DRONES = Convert.ToInt32(dr["ID_OPERADOR_DRONES"].ToString().Trim());
                        o_TGENM_ACREDITACION_DRONES.XID_OPERADOR_DRONES = CShrapEncryption.EncryptString(dr["ID_OPERADOR_DRONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_ACREDITACION_DRONES.NOMBRE_OPERADOR = dr["NOMBRE_OPERADOR"].ToString().Trim();
                        o_TGENM_ACREDITACION_DRONES.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_ACREDITACION_DRONES.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        o_TGENM_ACREDITACION_DRONES.NUMERO_ACREDITACION = Convert.ToInt32(dr["NUMERO_ACREDITACION"].ToString().Trim());
                        o_TGENM_ACREDITACION_DRONES.XNUMERO_ACREDITACION = CShrapEncryption.EncryptString(dr["NUMERO_ACREDITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_ACREDITACION_DRONES.DES_NUMERO_ACREDITACION = dr["DES_NUMERO_ACREDITACION"].ToString().Trim();
                        o_TGENM_ACREDITACION_DRONES.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_TGENM_ACREDITACION_DRONES.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_ACREDITACION_DRONES.Add(o_TGENM_ACREDITACION_DRONES);
                    }

                    cn.Close();
                    return l_GENM_ACREDITACION_DRONES;
                }
            }
        }

        public List<T_GENM_OPERADOR_DRONES> prd_sel_cb_Operador_Drones()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_cb_Operador", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_CbOperador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_OPERADOR_DRONES> l_GENM_OPERADOR_DRONES = new List<T_GENM_OPERADOR_DRONES>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_OPERADOR_DRONES o_TGENM_OPERADOR_DRONES = new T_GENM_OPERADOR_DRONES();
                        o_TGENM_OPERADOR_DRONES.ID_OPERADOR_DRONES = Convert.ToInt32(dr["ID_OPERADOR_DRONES"].ToString().Trim());
                        o_TGENM_OPERADOR_DRONES.XID_OPERADOR_DRONES = CShrapEncryption.EncryptString(dr["ID_OPERADOR_DRONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_OPERADOR_DRONES.NOMBRE_OPERADOR = dr["NOMBRE_OPERADOR"].ToString().Trim();
                        l_GENM_OPERADOR_DRONES.Add(o_TGENM_OPERADOR_DRONES);
                    }

                    cn.Close();
                    return l_GENM_OPERADOR_DRONES;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_Acreditacion(T_GENM_ACREDITACION_DRONES o_Acreditacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_inserta_Acreditacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Fecha_Acreditacion", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FECHA_ACREDITACION;
                    //cmd.Parameters.Add("In_Numero_Tarjeta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NUMERO_TARJETA);
                    //cmd.Parameters.Add("In_Nota_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NOTA_EXAMEN);
                    //cmd.Parameters.Add("In_Fecha_Examen", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FECHA_EXAMEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Acreditacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Acreditacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FEC_REG;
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

        public T_GENM_ACREDITACION_DRONES prd_det_acreditacion_drone(T_GENM_ACREDITACION_DRONES o_TGENM_ACREDITACION_DRONE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_detalle_Acreditacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_acreditacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_ACREDITACION_DRONE.XNUMERO_ACREDITACION.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Operador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ACREDITACION_DRONES obj_TGENM_ACREDITACION_DRONE = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_ACREDITACION_DRONE = new T_GENM_ACREDITACION_DRONES();
                        obj_TGENM_ACREDITACION_DRONE.NUMERO_ACREDITACION = 0;
                        obj_TGENM_ACREDITACION_DRONE.NOMBRE_OPERADOR = dr["FULLNAME_OPERADOR"].ToString().Trim();
                        obj_TGENM_ACREDITACION_DRONE.XID_OPERADOR_DRONES = CShrapEncryption.EncryptString(dr["ID_OPERADOR_DRONES"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_ACREDITACION_DRONE.XNUMERO_ACREDITACION = CShrapEncryption.EncryptString(dr["NUMERO_ACREDITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_ACREDITACION_DRONE.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_TGENM_ACREDITACION_DRONE.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_TGENM_ACREDITACION_DRONE.FECHA_ACREDITACION = DataUtil.ObjectToDateTimeNull(dr["FECHA_ACREDITACION"]);
                        obj_TGENM_ACREDITACION_DRONE.NUMERO_TARJETA = dr["NUMERO_TARJETA"].ToString().Trim();
                        obj_TGENM_ACREDITACION_DRONE.NOTA_EXAMEN = dr["NOTA_EXAMEN"].ToString().Trim();
                        obj_TGENM_ACREDITACION_DRONE.FECHA_EXAMEN = DataUtil.ObjectToDateTimeNull(dr["FECHA_EXAMEN"]);
                        obj_TGENM_ACREDITACION_DRONE.DES_NUMERO_ACREDITACION = dr["DES_NUMERO_ACREDITACION"].ToString().Trim();

                        obj_TGENM_ACREDITACION_DRONE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TGENM_ACREDITACION_DRONE;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Acreditacion(T_GENM_ACREDITACION_DRONES o_Acreditacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_actualiza_Acreditacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Numero_Acreditacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Acreditacion.XNUMERO_ACREDITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Fecha_Acreditacion", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FECHA_ACREDITACION;
                    //cmd.Parameters.Add("In_Numero_Tarjeta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NUMERO_TARJETA);
                    //cmd.Parameters.Add("In_Nota_Examen", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Acreditacion.NOTA_EXAMEN);
                    //cmd.Parameters.Add("In_Fecha_Examen", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FECHA_EXAMEN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Acreditacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Acreditacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Acreditacion.FEC_ACT;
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

        public Dictionary<string, object> prd_eliminar_Operador(T_GENM_OPERADOR_DRONES objOperador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_eliminar_Operador", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Operador_Drones", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(objOperador.XID_OPERADOR_DRONES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objOperador.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objOperador.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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
    }
}
