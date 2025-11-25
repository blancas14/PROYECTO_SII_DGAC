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
    public class T_GENM_NOTIFICACION_FO_DA : BaseConexion
    {
        public List<T_GENM_NOTIFICACION_FO> prd_pag_notificacion_fo(int Id_Persona_Juridica, int Id_Tipo_Suceso, string Id_Numero, int Id_Anio, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_pag_notificacion_fo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_No", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Suceso;
                    cmd.Parameters.Add("In_Numero_Noti", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Numero;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Anio;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_NOTIFICACION_FO> lNotificacion = new List<T_GENM_NOTIFICACION_FO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_NOTIFICACION_FO oNotificacion = new T_GENM_NOTIFICACION_FO();
                        oNotificacion.XID_NOTIFICACION_FO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NOTIFICACION_FO"]), VariablesWeb.AuthKey);
                        oNotificacion.FECHA_NOTI = DataUtil.ObjectToStringTryParse(dr["FECHA_NOTI"]);
                        oNotificacion.NUM_ANO_NOTI = DataUtil.ObjectToStringTryParse(dr["NUM_ANO_NOTI"]);
                        oNotificacion.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        oNotificacion.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        oNotificacion.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        lNotificacion.Add(oNotificacion);
                    }

                    cn.Close();

                    return lNotificacion;
                }
            }
        }

        public T_GENM_NOTIFICACION_FO prd_detalle_notificacion_fo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_NOTIFICACION_FO.prd_detalle_notificacion_fo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Notificacion_Fo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_NOTIFICACION_FO o_Notificacion = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Notificacion = new T_GENM_NOTIFICACION_FO();
                        o_Notificacion.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Notificacion.ANIO_NOTIFICACION = DataUtil.ObjectToStringTryParse(dr["ANIO_NOTIFICACION"]);
                        o_Notificacion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Notificacion.CODIGO_SUCESO = DataUtil.ObjectToString(dr["CODIGO_SUCESO"]);
                        o_Notificacion.CORREO_1 = DataUtil.ObjectToString(dr["CORREO"]);
                    }

                    cn.Close();

                    return o_Notificacion;
                }
            }
        }

    }
}
