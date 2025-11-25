using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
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
    public class T_GEND_AUTORIZACION_AMPLIACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_auto_ampliacion(T_GEND_AUTORIZACION_AMPLIACION o_Genm_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_auto_ampliacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XAUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_FIN;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Autorizacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Autorizacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Resolucion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_RESOLUCION;
                    cmd.Parameters.Add("In_Fecha_Peruano", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_PUBLICACION_PERUANO;
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.RESOLUCION_DIRECTORIAL;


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

        public List<T_GEND_AUTORIZACION_AMPLIACION> prd_select_auto_ampliacion(T_GEND_AUTORIZACION_AMPLIACION o_gend_autorizacion_ampliacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_auto_ampliacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_gend_autorizacion_ampliacion.XAUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_auto_ampliacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AUTORIZACION_AMPLIACION> l_Gend_autorizacion_ampliacion= new List<T_GEND_AUTORIZACION_AMPLIACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AUTORIZACION_AMPLIACION o_Gend_autorizacion_ampliacion = new T_GEND_AUTORIZACION_AMPLIACION();
                        o_Gend_autorizacion_ampliacion.XAUTORIZACION_AMPLIACION = CShrapEncryption.EncryptString(dr["ID_AUTORIZACION_AMPLIACION"].ToString(), VariablesWeb.AuthKey);
                        o_Gend_autorizacion_ampliacion.XAUTORIZACION = CShrapEncryption.EncryptString(dr["ID_AUTORIZACION"].ToString(), VariablesWeb.AuthKey);
                        o_Gend_autorizacion_ampliacion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString();
                        o_Gend_autorizacion_ampliacion.XFECHA_FIN = dr["FECHA_FIN"].ToString();
                        o_Gend_autorizacion_ampliacion.XFECHA_RESOLUCION = dr["FECHA_RESOLUCION"].ToString();
                        o_Gend_autorizacion_ampliacion.XFECHA_PUBLICACION_PERUANO = dr["FECHA_PUBLICACION_PERUANO"].ToString();
                        o_Gend_autorizacion_ampliacion.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECCIONAL"].ToString();
                        l_Gend_autorizacion_ampliacion.Add(o_Gend_autorizacion_ampliacion);
                    }

                    cn.Close();
                    return l_Gend_autorizacion_ampliacion;
                }
            }
        }
    }
}
