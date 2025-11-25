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
    public class T_GENM_PASAJERO_PERTUBADOR_DA : BaseConexion
    {
        public List<T_GENM_PASAJERO_PERTUBADOR> prd_lista_pasajero(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_lista_pasajero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PASAJERO_PERTUBADOR> l_Pasajero = new List<T_GENM_PASAJERO_PERTUBADOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PASAJERO_PERTUBADOR o_Pasajero = new T_GENM_PASAJERO_PERTUBADOR();
                        o_Pasajero.XID_PASAJERO_PERTUBADOR = CShrapEncryption.EncryptString(dr["ID_PASAJERO_PERTUBADOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pasajero.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Pasajero.ID_NACIONALIDAD = DataUtil.ObjectToIntTryParse(dr["ID_NACIONALIDAD"]);
                        o_Pasajero.ID_TIPO_GENERO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_GENERO"]);
                        o_Pasajero.NOMBRES = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_Pasajero.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]);
                        o_Pasajero.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]);
                        o_Pasajero.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Pasajero.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOCUMENTO"]);
                        o_Pasajero.DESC_GENERO = DataUtil.ObjectToStringTryParse(dr["DESC_GENERO"]);
                        o_Pasajero.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(dr["DESC_NACIONALIDAD"]);
                        o_Pasajero.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["FECHA_NACIMIENTO"]);
                        l_Pasajero.Add(o_Pasajero);
                    }

                    cn.Close();
                    return l_Pasajero;
                }
            }
        }
    }
}
