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
    public class T_GEND_ARCHIVO_DIGITAL_JIAC_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_expediente(T_GEND_ARCHIVO_DIGITAL_JIAC o_TGENM_EXPEDIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_INSERT_EXPEDIENTE_DIGITAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value =  Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_INFRACCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_TIPO_ARCHIVO_JIAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_EXPEDIENTE.OBSERVACION);
                    cmd.Parameters.Add("In_Nom_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_EXPEDIENTE.NOM_ARCHIVO);
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_EXPEDIENTE.NOM_FILE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EXPEDIENTE.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_TGENM_EXPEDIENTE.ID_USUARIO_REG);
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GEND_ARCHIVO_DIGITAL_JIAC> prd_sel_Pag_ArchivosJIAC(string XID_INFRACCION, string XID_TIPO_ARCHIVO_JIAC, int page = 0, int pageSIze = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_LISTA_EXPEDIENTE_DIGITAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    string _XID_TIPO_ARCHIVO_JIAC = "";
                    if (DataUtil.NullString(XID_TIPO_ARCHIVO_JIAC).Trim().Length == 0)
                        _XID_TIPO_ARCHIVO_JIAC = "0";
                    else
                        _XID_TIPO_ARCHIVO_JIAC = CShrapEncryption.DecryptString(XID_TIPO_ARCHIVO_JIAC.Trim(), VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Id_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INFRACCION.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoArchivoJIAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(_XID_TIPO_ARCHIVO_JIAC.Trim());
                    cmd.Parameters.Add("Out_Cur_ArchivosJIAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSIze;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_DIGITAL_JIAC> l_GEND_ARCHIVO_DIGITAL_JIAC = new List<T_GEND_ARCHIVO_DIGITAL_JIAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_DIGITAL_JIAC o_GEND_ARCHIVO_DIGITAL_JIAC = new T_GEND_ARCHIVO_DIGITAL_JIAC();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.ROW = Convert.ToInt32(dr["RNUM"].ToString());
                        o_GEND_ARCHIVO_DIGITAL_JIAC.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ARCHIVO_DIGITAL_JIAC.XID_ARCHIVO_DIGITAL_JIAC = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DIGITAL_JIAC"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ARCHIVO_DIGITAL_JIAC.NOM_ARCHIVO = dr["NOM_ARCHIVO"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.NOM_FILE = dr["NOM_FILE"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.DESC_ARCHIVO_JIAC = dr["DESC_ARCHIVO_JIAC"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_ARCHIVO_DIGITAL_JIAC.STR_USUARIO_REG = dr["STR_USUARIO_REG"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString());
                        o_GEND_ARCHIVO_DIGITAL_JIAC.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_ARCHIVO_DIGITAL_JIAC.Add(o_GEND_ARCHIVO_DIGITAL_JIAC);
                    }

                    cn.Close();

                    return l_GEND_ARCHIVO_DIGITAL_JIAC;
                }
            }
        }

        public T_GEND_ARCHIVO_DIGITAL_JIAC prd_detalle_Expediente (string XID_ARCHIVO_DIGITAL_JIAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_MSELECT_EXPEDIENTE_DIGITAL", cn))
                {
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ArchivoDigitalJIAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ARCHIVO_DIGITAL_JIAC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_ArchivosJIAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_DIGITAL_JIAC o_GEND_ARCHIVO_DIGITAL_JIAC = null;


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_GEND_ARCHIVO_DIGITAL_JIAC = new T_GEND_ARCHIVO_DIGITAL_JIAC();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ARCHIVO_DIGITAL_JIAC.XID_ARCHIVO_DIGITAL_JIAC = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DIGITAL_JIAC"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_ARCHIVO_DIGITAL_JIAC.NOM_ARCHIVO = dr["NOM_ARCHIVO"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.NOM_FILE = dr["NOM_FILE"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_ARCHIVO_DIGITAL_JIAC.STR_USUARIO_REG = dr["STR_USUARIO_REG"].ToString();
                        o_GEND_ARCHIVO_DIGITAL_JIAC.FEC_REG = Convert.ToDateTime(dr["FEC_REG"].ToString());
                    }

                    cn.Close();

                    return o_GEND_ARCHIVO_DIGITAL_JIAC;
                }
            }
        }

        public Dictionary<string, object> prd_Eliminar_Expediente(T_GEND_ARCHIVO_DIGITAL_JIAC o_TGENM_EXPEDIENTE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.PRD_DELETE_EXPEDIENTE_DIGITAL", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_ArchivoDigitalJIAC", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EXPEDIENTE.XID_ARCHIVO_DIGITAL_JIAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EXPEDIENTE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fecha", OracleDbType.Date, ParameterDirection.Input).Value = Variables.FechaHoy ;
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

    }
}
