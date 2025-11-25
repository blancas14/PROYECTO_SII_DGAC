using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_GEND_ENVIOS_SINOV_DA : BaseConexion
    {
        public List<T_GEND_ENVIOS_SINOV> prd_select_bandeja_sinov(string Index, int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SINOV.prd_select_bandeja_sinov", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Sinov", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_CT);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ENVIOS_SINOV> l_Bandeja = new List<T_GEND_ENVIOS_SINOV>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ENVIOS_SINOV o_Bandeja = new T_GEND_ENVIOS_SINOV();
                        o_Bandeja.XID_ENVIOS_SINOV = CShrapEncryption.EncryptString(dr["ID_ENVIOS_SINOV"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Bandeja.XID_SINOV_DGAC = CShrapEncryption.EncryptString(dr["ID_SINOV_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Bandeja.ID_SINOV_DGAC = DataUtil.ObjectToIntTryParse(dr["ID_SINOV_DGAC"]);
                        o_Bandeja.ID_SITUACION_FO = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_FO"]);
                        o_Bandeja.XFECHA_ENVIO_I = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_I"]);
                        o_Bandeja.XFECHA_RECEPCION_I = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_I"]);
                        o_Bandeja.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Bandeja.LOGIN_I = DataUtil.ObjectToStringTryParse(dr["LOGIN_I"]);
                        o_Bandeja.XFECHA_RECEPCION_F = DataUtil.ObjectToStringTryParse(dr["FECHA_RECEPCION_F"]);
                        o_Bandeja.RESPUESTA = DataUtil.ObjectToStringTryParse(dr["RESPUESTA"]);
                        o_Bandeja.XFECHA_ENVIO_F = DataUtil.ObjectToStringTryParse(dr["FECHA_ENVIO_F"]);
                        o_Bandeja.LOGIN_F = DataUtil.ObjectToStringTryParse(dr["LOGIN_F"]);
                        o_Bandeja.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        o_Bandeja.DESC_SITUACION = DataUtil.ObjectToStringTryParse(dr["DESC_SITUACION"]);
                        l_Bandeja.Add(o_Bandeja);
                    }

                    cn.Close();
                    return l_Bandeja;
                }
            }
        }
    }
}
