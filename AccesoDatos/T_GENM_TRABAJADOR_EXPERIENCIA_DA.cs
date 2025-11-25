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
    public class T_GENM_TRABAJADOR_EXPERIENCIA_DA : BaseConexion
    {
        public Dictionary<string, object> PRD_INSERT_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_EXPERIENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Experiencia.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Experiencia.TIPO_INSTITUCION);
                    cmd.Parameters.Add("In_Institucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.DESC_CARGO);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Experiencia.FECHA_INGRESO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Experiencia.FECHA_TERMINO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Experiencia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Experiencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Experiencia.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> PRD_UPDATE_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_EXPERIENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Experiencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Experiencia.XID_TRABAJADOR_EXPERIENCIA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Experiencia.XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Institucion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_Experiencia.TIPO_INSTITUCION);
                    cmd.Parameters.Add("In_Institucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.ENTIDAD_CONOCIMIENTO);
                    cmd.Parameters.Add("In_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.DESC_CARGO);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Experiencia.FECHA_INGRESO);
                    cmd.Parameters.Add("In_Fecha_Termino", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Experiencia.FECHA_TERMINO);
                    cmd.Parameters.Add("In_Nombre_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.NOMBRE_ARCHIVO);
                    cmd.Parameters.Add("In_Nombre_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_Experiencia.NOMBRE_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Experiencia.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Experiencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Experiencia.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public List<T_GENM_TRABAJADOR_EXPERIENCIA> PRD_PAG_EXPERIENCIA(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_EXPERIENCIA", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Experiencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR_EXPERIENCIA> l_GENM_TRABAJADOR_EXPERIENCIA = new List<T_GENM_TRABAJADOR_EXPERIENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR_EXPERIENCIA o_GENM_TRABAJADOR_EXPERIENCIA = new T_GENM_TRABAJADOR_EXPERIENCIA();
                        o_GENM_TRABAJADOR_EXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_EXPERIENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_TRABAJADOR_EXPERIENCIA.NUM_MESES = DataUtil.NullString(dr["NUM_MESES"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.CANTIDAD = DataUtil.ObjectToDecimal(dr["CANTIDAD"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.DESC_TIPO_INSTITUCION = DataUtil.NullString(dr["DESC_TIPO_INSTITUCION"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.ENTIDAD_CONOCIMIENTO = DataUtil.NullString(dr["ENTIDAD_CONOCIMIENTO"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.DESC_CARGO = DataUtil.NullString(dr["DESC_CARGO"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.FECHA_INGRESO = DataUtil.NullString(dr["FECHA_INGRESO"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.FECHA_TERMINO = DataUtil.NullString(dr["FECHA_TERMINO"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.ID_TRABAJADOR_FILE_EXP = DataUtil.ObjectToInt32(dr["ID_TRABAJADOR_FILE_EXP"]);
                        o_GENM_TRABAJADOR_EXPERIENCIA.XID_TRABAJADOR_FILE_EXP = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_FILE_EXP"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_TRABAJADOR_EXPERIENCIA.Add(o_GENM_TRABAJADOR_EXPERIENCIA);
                    }

                    cn.Close();
                    return l_GENM_TRABAJADOR_EXPERIENCIA;
                }
            }
        }


        public T_GENM_TRABAJADOR_EXPERIENCIA PRD_MSELEC_EXPERIENCIA(T_GENM_TRABAJADOR_EXPERIENCIA o_T_GENM_TRABAJADOR_EXPERIENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELEC_EXPERIENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_In_Trabajador_Experiencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_TRABAJADOR_EXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Ou_Cur_Experiencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TRABAJADOR_EXPERIENCIA obj_T_GENM_TRABAJADOR_EXPERIENCIA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA = new T_GENM_TRABAJADOR_EXPERIENCIA();
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_EXPERIENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.XID_HTRABAJADOR = CShrapEncryption.EncryptString(dr["ID_HTRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.XID_TRABAJADOR = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.FECHA_INGRESO =  DataUtil.NullString(dr["FECHA_INGRESO"]);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.FECHA_TERMINO = DataUtil.NullString(dr["FECHA_TERMINO"]);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.DESC_CARGO = DataUtil.NullString(dr["DESC_CARGO"]);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.ENTIDAD_CONOCIMIENTO = DataUtil.NullString(dr["ENTIDAD_CONOCIMIENTO"]);
                        obj_T_GENM_TRABAJADOR_EXPERIENCIA.TIPO_INSTITUCION = DataUtil.ObjectToInt32(dr["TIPO_INSTITUCION"]).ToString();
                    }

                    cn.Close();
                    return obj_T_GENM_TRABAJADOR_EXPERIENCIA;

                }
            }
        }

        public T_GENM_TR_FILE_EXPERIENCIA PRD_MSELECT_FILE_EXP(T_GENM_TR_FILE_EXPERIENCIA o_T_GENM_TR_FILE_EXPERIENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_MSELECT_FILE_EXP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador_FIle_Exp", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_FILE_EXP.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File_Exp", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_TR_FILE_EXPERIENCIA obj_T_GENM_TR_FILE_EXPERIENCIA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_GENM_TR_FILE_EXPERIENCIA = new T_GENM_TR_FILE_EXPERIENCIA();
                        obj_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_EXPERIENCIA = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_EXPERIENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.XID_TRABAJADOR_FILE_EXP = CShrapEncryption.EncryptString(dr["ID_TRABAJADOR_FILE_EXP"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.NOMBRE_ARCHIVO = DataUtil.NullString(dr["NOMBRE_ARCHIVO"]);
                        obj_T_GENM_TR_FILE_EXPERIENCIA.DESC_FILE = DataUtil.NullString(dr["DESC_FILE"]);

                    }

                    cn.Close();
                    return obj_T_GENM_TR_FILE_EXPERIENCIA;

                }
            }
        }

        public Dictionary<string, object> PRD_REMOVE_EXPERIENCIA_TR(T_GENM_TRABAJADOR_EXPERIENCIA o_Experiencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_REMOVE_EXPERIENCIA_TR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_In_Trabajador_Experiencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_Experiencia.XID_TRABAJADOR_EXPERIENCIA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Experiencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Experiencia.FEC_ACT;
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


        public List<T_GENM_CONTRATO_TRABAJADOR> PRD_PAG_SERVICIO_DGAC(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_SERVICIO_DGAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Servicio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CONTRATO_TRABAJADOR> l_GENM_CONTRATO_TRABAJADOR = new List<T_GENM_CONTRATO_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTRATO_TRABAJADOR o_GENM_CONTRATO_TRABAJADOR = new T_GENM_CONTRATO_TRABAJADOR();
                        o_GENM_CONTRATO_TRABAJADOR.NUM_MESES = DataUtil.NullString(dr["NUM_MESES"]);
                        o_GENM_CONTRATO_TRABAJADOR.CANTIDAD = DataUtil.ObjectToDecimal(dr["CANTIDAD"]);
                        o_GENM_CONTRATO_TRABAJADOR.DESC_DIRECCION_MTC = DataUtil.NullString(dr["DESC_DIRECCION_MTC"]);
                        o_GENM_CONTRATO_TRABAJADOR.DESC_COORDINACION = DataUtil.NullString(dr["DESC_COORDINACION"]);
                        o_GENM_CONTRATO_TRABAJADOR.DESC_TIPO_CONTRATO = DataUtil.NullString(dr["DESC_TIPO_CONTRATO"]);
                        o_GENM_CONTRATO_TRABAJADOR.FECHA_INGRESO = DataUtil.NullString(dr["FECHA_INGRESO"]);
                        o_GENM_CONTRATO_TRABAJADOR.FECHA_TERMINO = DataUtil.NullString(dr["FECHA_TERMINO"]);

                        l_GENM_CONTRATO_TRABAJADOR.Add(o_GENM_CONTRATO_TRABAJADOR);
                    }

                    cn.Close();
                    return l_GENM_CONTRATO_TRABAJADOR;
                }
            }
        }

    }
}
