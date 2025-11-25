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
    public class T_GENM_DISTRITO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_DISTRITO> prd_select_distrito(string id_provincia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_distrito", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    string prueba = CShrapEncryption.DecryptString(id_provincia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_provincia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(id_provincia, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_DISTRITO> l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_DISTRITO o_TGENM_DISTRITO = new T_GENM_DISTRITO();
                        o_TGENM_DISTRITO.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_DISTRITO.XDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);
                        
                        //PARA LOS CONTACTOS
                        o_TGENM_DISTRITO.XID_CDISTRITO = CShrapEncryption.EncryptString(dr["ID_DISTRITO"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_DISTRITO.Add(o_TGENM_DISTRITO);
                    }

                    cn.Close();
                    return l_GENM_DISTRITO;
                }
            }
        }
    }
}
