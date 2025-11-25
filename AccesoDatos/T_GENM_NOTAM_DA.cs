using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_NOTAM_DA : BaseConexion
    {
        public List<T_GENM_NOTAM> prd_pag_notam(int Id_Aerodromo, int Id_Ano, int Id_Numero, string str_fec_ini, string str_fec_fin, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_pag_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aerodromo);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("In_Id_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Numero);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTAM> Notam = new List<T_GENM_NOTAM>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();
                        o_Notam.XID_NOTAM = CShrapEncryption.EncryptString(dr["ID_NOTAM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Notam.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        o_Notam.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Notam.FECHA_HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_HORA_INICIO"]);
                        o_Notam.FECHA_HORA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_HORA_FIN"]);
                        o_Notam.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Notam.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Notam.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_Notam.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        Notam.Add(o_Notam);
                    }

                    cn.Close();
                    return Notam;
                }
            }
        }

        public T_GENM_NOTAM prd_get_notam(string Id_Notam)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notam", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Notam.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_NOTAM o_Notam = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Notam = new T_GENM_NOTAM();
                        o_Notam.XID_NOTAM = CShrapEncryption.EncryptString(dr["ID_NOTAM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Notam.ID_NOTAM = DataUtil.ObjectToIntTryParse(dr["ID_NOTAM"]);
                        o_Notam.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Notam.FECHA_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_INICIO"]).Date;
                        o_Notam.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                        o_Notam.FECHA_FIN = DataUtil.ObjectToDateTime(dr["FECHA_FIN"]).Date;
                        o_Notam.HORA_FIN = DataUtil.ObjectToStringTryParse(dr["HORA_FIN"]);
                        o_Notam.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Notam.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                    }

                    List<T_GEND_ARCHIVO_NOTAM> l_Archivo = new List<T_GEND_ARCHIVO_NOTAM>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_ARCHIVO_NOTAM o_Archivo = new T_GEND_ARCHIVO_NOTAM();
                        o_Archivo.ID_ARCHIVO_NOTAM = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_NOTAM"]);
                        o_Archivo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Archivo.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Archivo.Add(o_Archivo);
                    }
                    o_Notam.l_T_Gend_Archivo_Notam = l_Archivo;
                    cn.Close();

                    return o_Notam;
                }
            }
        }
        public Dictionary<string, object> prd_insertar_notam(T_GENM_NOTAM o_Notam)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_insertar_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Notam", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Monitoreo_Notam", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Flg", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Notam", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Notam.XID_NOTAM.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Notam.ID_AERODROMO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Notam.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.HORA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Notam.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Hora_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.HORA_FIN;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.COMENTARIO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Notam.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Notam.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Notam.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Notam", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("Id_Monitoreo_Notam", cmd.Parameters[3].Value.ToString().Trim());
                    result.Add("Numero", cmd.Parameters[4].Value.ToString().Trim());
                    result.Add("Condicion", cmd.Parameters[5].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public Dictionary<string, object> prd_update_notam(T_GENM_NOTAM o_Notam)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_update_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Notam", OracleDbType.Int32).Direction = ParameterDirection.Output;

                                        
                    cmd.Parameters.Add("In_Id_Notam", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Notam.XID_NOTAM.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Notam.ID_AERODROMO;
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Notam.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Hora_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.HORA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Notam.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Hora_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.HORA_FIN;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.COMENTARIO;
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Notam.ARCHIVO_LISTA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Notam.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Notam.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Notam.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Notam", cmd.Parameters[2].Value.ToString().Trim());

                    return result;


                }
            }
        }
        public List<T_GENM_NOTAM> prd_rpt_notam(int Id_Aerodromo = 0, int Id_Ano = 0, int Id_Numero = 0, string str_fec_ini = "", string str_fec_fin = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_rpt_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aerodromo);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("In_Id_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Numero);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTAM> l_Notam = new List<T_GENM_NOTAM>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();
                        o_Notam.XID_NOTAM = CShrapEncryption.EncryptString(dr["ID_NOTAM"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Notam.IATA = DataUtil.ObjectToStringTryParse(dr["IATA"]);
                        o_Notam.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Notam.FECHA_HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Notam.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                        o_Notam.FECHA_HORA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_Notam.HORA_FIN = DataUtil.ObjectToStringTryParse(dr["HORA_FIN"]);
                        o_Notam.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        o_Notam.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Notam.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        l_Notam.Add(o_Notam);
                    }

                    cn.Close();
                    return l_Notam;
                }
            }
        }
        public List<T_GENM_MONITOREO_NOTAM> prd_get_monitoreo_notam(string Id_Notam)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_monitoreo_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notam", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Notam.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MONITOREO_NOTAM> l_Notam = new List<T_GENM_MONITOREO_NOTAM>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MONITOREO_NOTAM o_Notam = new T_GENM_MONITOREO_NOTAM();
                        o_Notam.ID_MONITOREO_NOTAM = DataUtil.ObjectToIntTryParse(dr["ID_MONITOREO_NOTAM"]);
                        o_Notam.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        o_Notam.COMENTARIO = DataUtil.ObjectToStringTryParse(dr["COMENTARIO"]);
                        o_Notam.FECHA_HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Notam.HORA_INICIO = DataUtil.ObjectToStringTryParse(dr["HORA_INICIO"]);
                        o_Notam.FECHA_HORA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_Notam.HORA_FIN = DataUtil.ObjectToStringTryParse(dr["HORA_FIN"]);
                        o_Notam.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_Notam.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Notam.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        l_Notam.Add(o_Notam);
                    }

                    cn.Close();
                    return l_Notam;
                }
            }
        }

        public List<T_GENM_NOTAM> prd_get_nro_notam(int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_nro_notam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTAM> l_Notam = new List<T_GENM_NOTAM>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTAM o_Notam = new T_GENM_NOTAM();
                        o_Notam.ID_NOTAM = DataUtil.ObjectToIntTryParse(dr["ID_NOTAM"]); ;
                        o_Notam.NUMERO_GENERADO = DataUtil.ObjectToStringTryParse(dr["NUMERO_GENERADO"]);
                        l_Notam.Add(o_Notam);
                    }

                    cn.Close();
                    return l_Notam;
                }
            }
        }
    }
}
