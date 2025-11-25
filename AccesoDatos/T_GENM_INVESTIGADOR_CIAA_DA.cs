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
    public class T_GENM_INVESTIGADOR_CIAA_DA : BaseConexion
    {
        public List<T_GENM_INVESTIGADOR_CIAA> prd_search_investigador_ciaa(string NOMBRE_COMPLETO, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SEARCH_INVESTIGADOR_CIAA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Investigador_Ciaa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INVESTIGADOR_CIAA> lGenmInvestigadorCiaa = new List<T_GENM_INVESTIGADOR_CIAA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA();
                        oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INVESTIGADOR_CIAA"]), VariablesWeb.AuthKey);
                        oGenmInvestigadorCiaa.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        oGenmInvestigadorCiaa.CODIGO_TRABAJADOR = DataUtil.ObjectToString(dr["ID_TRABAJADOR"]);
                        oGenmInvestigadorCiaa.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        oGenmInvestigadorCiaa.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        oGenmInvestigadorCiaa.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmInvestigadorCiaa.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        oGenmInvestigadorCiaa.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        oGenmInvestigadorCiaa.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        oGenmInvestigadorCiaa.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[4].Value));
                        lGenmInvestigadorCiaa.Add(oGenmInvestigadorCiaa);
                    }

                    cn.Close();

                    return lGenmInvestigadorCiaa;
                }
            }
        }

        public List<T_GENM_INVESTIGADOR_CIAA> prd_select_investigador_ciaa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_INVESTIGADOR_CIAA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Investigador_Ciaa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INVESTIGADOR_CIAA> lGenmInvestigadorCiaa = new List<T_GENM_INVESTIGADOR_CIAA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA();
                        oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INVESTIGADOR_CIAA"]), VariablesWeb.AuthKey);
                        oGenmInvestigadorCiaa.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmInvestigadorCiaa.Add(oGenmInvestigadorCiaa);
                    }

                    cn.Close();

                    return lGenmInvestigadorCiaa;
                }
            }
        }

        public T_GENM_INVESTIGADOR_CIAA prd_get_investigador_ciaa(string XID_INVESTIGADOR_CIAA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_INVESTIGADOR_CIAA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Investigador_Ciaa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_INVESTIGADOR_CIAA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Investigador_Ciaa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmInvestigadorCiaa = new T_GENM_INVESTIGADOR_CIAA();
                        oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INVESTIGADOR_CIAA"]), VariablesWeb.AuthKey);
                        oGenmInvestigadorCiaa.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        oGenmInvestigadorCiaa.CODIGO_TRABAJADOR = DataUtil.ObjectToString(dr["ID_TRABAJADOR"]);
                        oGenmInvestigadorCiaa.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        oGenmInvestigadorCiaa.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        oGenmInvestigadorCiaa.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oGenmInvestigadorCiaa.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        oGenmInvestigadorCiaa.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        oGenmInvestigadorCiaa.CARGO = DataUtil.ObjectToString(dr["CARGO"]);
                        oGenmInvestigadorCiaa.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        oGenmInvestigadorCiaa.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        oGenmInvestigadorCiaa.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        oGenmInvestigadorCiaa.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        oGenmInvestigadorCiaa.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return oGenmInvestigadorCiaa;
                }
            }
        }

        public Dictionary<string, object> prd_insert_investigador_ciaa(T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_INSERT_INVESTIGADOR_CIAA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmInvestigadorCiaa.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oGenmInvestigadorCiaa.DESCRIPCION);
                    cmd.Parameters.Add("In_Archivo_Foto", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ARCHIVO_FOTO;
                    cmd.Parameters.Add("In_Archivo_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ARCHIVO_FIRMA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.FEC_REG;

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

        public Dictionary<string, object> prd_update_investigador_ciaa(T_GENM_INVESTIGADOR_CIAA oGenmInvestigadorCiaa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_UPDATE_INVESTIGADOR_CIAA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Investigador_Ciaa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oGenmInvestigadorCiaa.XID_INVESTIGADOR_CIAA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oGenmInvestigadorCiaa.DESCRIPCION);
                    cmd.Parameters.Add("In_Archivo_Foto", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ARCHIVO_FOTO;
                    cmd.Parameters.Add("In_Archivo_Firma", OracleDbType.Varchar2, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ARCHIVO_FIRMA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(oGenmInvestigadorCiaa.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oGenmInvestigadorCiaa.FEC_REG;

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

        public List<T_GENM_TRABAJADOR> prd_select_trabajador()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRABAJADOR> lGenmTrabajador = new List<T_GENM_TRABAJADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRABAJADOR oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        lGenmTrabajador.Add(oGenmTrabajador);
                    }

                    cn.Close();

                    return lGenmTrabajador;
                }
            }
        }

        public T_GENM_TRABAJADOR prd_get_trabajador(string XID_TRABAJADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_TRABAJADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRABAJADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Trabajador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRABAJADOR oGenmTrabajador = null;

                   DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGenmTrabajador = new T_GENM_TRABAJADOR();
                        oGenmTrabajador.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        oGenmTrabajador.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        oGenmTrabajador.CARGO = DataUtil.ObjectToString(dr["CARGO"]);
                        oGenmTrabajador.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        oGenmTrabajador.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                    }

                    cn.Close();

                    return oGenmTrabajador;
                }
            }
        }
    }
}
