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
    public class T_GEND_ADJUNTO_INFRACCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_documento(T_GEND_ADJUNTO_INFRACCION o_GEND_ADJUNTO_INFRACCION)
        {
             using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_inserta_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infraccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GEND_ADJUNTO_INFRACCION.XID_DETALLE_INFRACCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Nom_Adjunto", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.NOM_ARCHIVO.ToString().Trim();
                    cmd.Parameters.Add("In_Nom_File", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.NOM_FILE.ToString().Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_ADJUNTO_INFRACCION.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", Convert.ToString(cmd.Parameters[9].Value).Trim());

                    return result;
                }
            }
        }

        public List<T_GEND_ADJUNTO_INFRACCION> prd_select_adjuntos_expediente(string xid_detalle_infrac, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_select_adjuntos", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Detalle_Infraccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_detalle_infrac,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Adjuntos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ADJUNTO_INFRACCION> l_GEND_ADJUNTO_INFRACCION = new List<T_GEND_ADJUNTO_INFRACCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ADJUNTO_INFRACCION o_GEND_ADJUNTO_INFRACCION = new T_GEND_ADJUNTO_INFRACCION();
                        o_GEND_ADJUNTO_INFRACCION.XID_ADJUNTO = CShrapEncryption.EncryptString(dr["ID_ADJUNTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ADJUNTO_INFRACCION.XID_INFRACCION = CShrapEncryption.EncryptString(dr["ID_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ADJUNTO_INFRACCION.XID_DETALLE_INFRACCION = CShrapEncryption.EncryptString(dr["ID_DETALLE_INFRACCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GEND_ADJUNTO_INFRACCION.NOM_ARCHIVO = dr["NOM_ARCHIVO"].ToString().Trim();
                        o_GEND_ADJUNTO_INFRACCION.NOM_FILE= dr["NOM_FILE"].ToString().Trim();
                        o_GEND_ADJUNTO_INFRACCION.STR_FEC_REG = dr["STR_FEC_REG"].ToString().Trim();
                        o_GEND_ADJUNTO_INFRACCION.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_ADJUNTO_INFRACCION.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GEND_ADJUNTO_INFRACCION.Add(o_GEND_ADJUNTO_INFRACCION);
                    }

                    cn.Close();
                    return l_GEND_ADJUNTO_INFRACCION;
                }
            }
        }

        public T_GEND_ADJUNTO_INFRACCION prd_detalle_documento(T_GEND_ADJUNTO_INFRACCION o_Genm_Documento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_JUNTA_INFRACCIONES.prd_detalle_documento", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Adjunto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Documento.XID_ADJUNTO,VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ADJUNTO_INFRACCION obj_Genm_Documento = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Documento = new T_GEND_ADJUNTO_INFRACCION();
                        obj_Genm_Documento.XID_ADJUNTO = CShrapEncryption.EncryptString(dr["ID_ADJUNTO"].ToString().Trim(),VariablesWeb.AuthKey);
                        obj_Genm_Documento.NOM_ARCHIVO = dr["NOM_ARCHIVO"].ToString().Trim();
                        obj_Genm_Documento.NOM_FILE = dr["NOM_FILE"].ToString().Trim();
                        obj_Genm_Documento.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    cn.Close();
                    return obj_Genm_Documento;
                }
            }
        }

    }
}
