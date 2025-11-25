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
    public class T_GENM_DATOS_VEHICULO_NO_DA : BaseConexion
    {
        public List<T_GENM_DATOS_VEHICULO_NO> prd_lista_datos_vehiculo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_lista_datos_vehiculo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_NO", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DATOS_VEHICULO_NO> l_Dato_Vehiculo = new List<T_GENM_DATOS_VEHICULO_NO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DATOS_VEHICULO_NO o_Datos_Vehiculo = new T_GENM_DATOS_VEHICULO_NO();
                        o_Datos_Vehiculo.XID_DATOS_VEHICULO_NO = CShrapEncryption.EncryptString(dr["ID_DATOS_VEHICULO_NO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Datos_Vehiculo.VEHICULO = DataUtil.ObjectToStringTryParse(dr["VEHICULO"]);
                        o_Datos_Vehiculo.PLACA_RODAJE = DataUtil.ObjectToStringTryParse(dr["PLACA_RODAJE"]);
                        o_Datos_Vehiculo.CODIGO_AD = DataUtil.ObjectToStringTryParse(dr["CODIGO_AD"]);
                        o_Datos_Vehiculo.PROPIETARIO = DataUtil.ObjectToStringTryParse(dr["PROPIETARIO"]);
                        l_Dato_Vehiculo.Add(o_Datos_Vehiculo);
                    }

                    cn.Close();
                    return l_Dato_Vehiculo;
                }
            }
        }
    }
}
