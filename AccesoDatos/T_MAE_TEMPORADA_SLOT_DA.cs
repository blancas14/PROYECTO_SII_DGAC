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
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_MAE_TEMPORADA_SLOT_DA : BaseConexion
    {
        public List<T_MAE_TEMPORADA_SLOT> prd_select_temporada_slot()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMPORADA_SLOT> T_Mae_Lista = new List<T_MAE_TEMPORADA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMPORADA_SLOT o_T_Mae_Lista = new T_MAE_TEMPORADA_SLOT();
                        o_T_Mae_Lista.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }

        public T_MAE_TEMPORADA_SLOT prd_get_temporada_slot(int In_Temporada_Slot)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = In_Temporada_Slot;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_TEMPORADA_SLOT o_T_Mae_Lista = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Mae_Lista = new T_MAE_TEMPORADA_SLOT();
                        o_T_Mae_Lista.XID_TEMPORADA_SLOT = CShrapEncryption.EncryptString(dr["ID_TEMPORADA_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Lista.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_T_Mae_Lista.FECHA_INICIO = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_INICIO"]).Date;
                        o_T_Mae_Lista.FECHA_FIN = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_FIN"]).Date;
                    }

                    cn.Close();
                    return o_T_Mae_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_temporada_slot(T_MAE_TEMPORADA_SLOT o_Temporada)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_insertar_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Temporada.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Temporada.ABREVIATURA).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Temporada.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Temporada.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Temporada.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temporada.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Temporada.FEC_REG;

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

        public Dictionary<string, object> prd_update_temporada_slot(T_MAE_TEMPORADA_SLOT o_Temporada)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_update_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temporada.ID_TEMPORADA_SLOT;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Temporada.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Temporada.ABREVIATURA).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Temporada.FECHA_INICIO).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Temporada.FECHA_FIN).Date;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Temporada.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Temporada.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Temporada.FEC_ACT;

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

        public List<T_MAE_TEMPORADA_SLOT> prd_pag_temporada_slot(string Id_Abreviatura, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_pag_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Id_Abreviatura).ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMPORADA_SLOT> l_Datos = new List<T_MAE_TEMPORADA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMPORADA_SLOT o_Datos = new T_MAE_TEMPORADA_SLOT();
                        o_Datos.XID_TEMPORADA_SLOT = CShrapEncryption.EncryptString(dr["ID_TEMPORADA_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Datos.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_Datos.DESC_FECHA_INICIO = DataUtil.ObjectToStringTryParse(dr["FECHA_INICIO"]);
                        o_Datos.DESC_FECHA_FIN = DataUtil.ObjectToStringTryParse(dr["FECHA_FIN"]);
                        o_Datos.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Datos.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_Datos.ESTADO_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FLG_ESTADO"]);
                        o_Datos.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Datos.Add(o_Datos);
                    }

                    cn.Close();
                    return l_Datos;
                }
            }
        }

        public T_MAE_TEMPORADA_SLOT prd_select_temporada_slot(int In_Temporada_Slot)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_select_temporada_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = In_Temporada_Slot;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_TEMPORADA_SLOT o_T_Mae_Lista = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Mae_Lista = new T_MAE_TEMPORADA_SLOT();
                        o_T_Mae_Lista.XID_TEMPORADA_SLOT = CShrapEncryption.EncryptString(dr["ID_TEMPORADA_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Lista.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        o_T_Mae_Lista.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_Mae_Lista.FECHA_INICIO = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_INICIO"]).Date;
                        o_T_Mae_Lista.FECHA_FIN = DataUtil.ObjectToDateTimeTryParse(dr["FECHA_FIN"]).Date;
                    }

                    cn.Close();
                    return o_T_Mae_Lista;
                }
            }
        }
        public List<T_MAE_TEMPORADA_SLOT> prd_get_temporada_psa_discus(int Id_Empresa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_temporada_psa_discus", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Empresa;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMPORADA_SLOT> T_Mae_Lista = new List<T_MAE_TEMPORADA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMPORADA_SLOT o_T_Mae_Lista = new T_MAE_TEMPORADA_SLOT();
                        o_T_Mae_Lista.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
        public List<T_MAE_TEMPORADA_SLOT> prd_get_temporada_asig_slot()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_temporada_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TEMPORADA_SLOT> T_Mae_Lista = new List<T_MAE_TEMPORADA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TEMPORADA_SLOT o_T_Mae_Lista = new T_MAE_TEMPORADA_SLOT();
                        o_T_Mae_Lista.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_TEMPORADA_SLOT"]);
                        o_T_Mae_Lista.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_T_Mae_Lista.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        T_Mae_Lista.Add(o_T_Mae_Lista);
                    }

                    cn.Close();
                    return T_Mae_Lista;
                }
            }
        }
    }
}
