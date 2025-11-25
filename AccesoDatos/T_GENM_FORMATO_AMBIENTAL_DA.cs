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
    public class T_GENM_FORMATO_AMBIENTAL_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_inserta_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Formato.CODIGO.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.NOMBRE_FORMATO).ToUpper();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_Formato.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_Formato.FECHA_REVISION).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.ID_TIPO_FORMATO_AMBIENTAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Formato.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Formato.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FEC_REG;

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
        public Dictionary<string, object> prd_actualiza_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_actualiza_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Formato.XID_FORMATO_AMBIENTAL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Formato.CODIGO.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.NOMBRE_FORMATO).ToUpper();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_Formato.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_Formato.FECHA_REVISION).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.ID_TIPO_FORMATO_AMBIENTAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Formato.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Formato.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FEC_ACT;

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

        public List<T_GENM_FORMATO_AMBIENTAL> prd_pag_formato_ambiental(string CODIGO, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_pag_formato_ambiental", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_CODIGO", OracleDbType.Varchar2, ParameterDirection.Input).Value = CODIGO.Trim().ToUpper();
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FORMATO_AMBIENTAL> l_Formato = new List<T_GENM_FORMATO_AMBIENTAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FORMATO_AMBIENTAL o_Formato = new T_GENM_FORMATO_AMBIENTAL();
                        o_Formato.ID_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_AMBIENTAL"]);
                        o_Formato.XID_FORMATO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_FORMATO_AMBIENTAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Formato.CODIGO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        o_Formato.NOMBRE_FORMATO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FORMATO"]);
                        o_Formato.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Formato.REVISION = DataUtil.ObjectToIntTryParse(dr["REVISION"]);
                        o_Formato.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_Formato.TotalVirtual = Convert.ToInt32(cmd.Parameters[3].Value.ToString().Trim());
                        l_Formato.Add(o_Formato);
                    }

                    cn.Close();
                    return l_Formato;
                }
            }
        }

        public T_GENM_FORMATO_AMBIENTAL prd_detalle_formato(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_detalle_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_FORMATO_AMBIENTAL Formato = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Formato = new T_GENM_FORMATO_AMBIENTAL();
                        Formato.ID_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_FORMATO_AMBIENTAL"]);
                        Formato.XID_FORMATO_AMBIENTAL = CShrapEncryption.EncryptString(dr["ID_FORMATO_AMBIENTAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        Formato.CODIGO_FORMATO = DataUtil.ObjectToStringTryParse(dr["CODIGO"]);
                        Formato.NOMBRE_FORMATO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FORMATO"]);
                        Formato.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        Formato.REVISION = DataUtil.ObjectToIntTryParse(dr["REVISION"]);
                        Formato.FECHA_REVISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_REVISION"]);
                        Formato.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        Formato.ID_TIPO_FORMATO_AMBIENTAL = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_FORMATO_AMBIENTAL"]);
                    }

                    cn.Close();
                    return Formato;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_rev_formato(T_GENM_FORMATO_AMBIENTAL o_Formato)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_AMBIENTAL.prd_inserta_rev_formato", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Formato_Ambiental", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Formato.XID_FORMATO_AMBIENTAL.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Formato.CODIGO.Trim().ToUpper().Replace(" ", "");
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.NOMBRE_FORMATO).ToUpper();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Formato.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Revision", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.REVISION);
                    cmd.Parameters.Add("In_Fecha_Revision", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FECHA_REVISION == null ? DataUtil.ObjectToDateTime(o_Formato.FEC_ACT).Date : DataUtil.ObjectToDateTime(o_Formato.FECHA_REVISION).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Formato", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Formato.ID_TIPO_FORMATO_AMBIENTAL);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Formato.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Formato.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Formato.FEC_REG;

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
