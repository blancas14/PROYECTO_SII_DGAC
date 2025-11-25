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
    public class T_GENM_PROVINCIA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_PROVINCIA> prd_select_provicnia(string id_departamento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_provincia", cn))
                {
                    //id_departamento = "HE6N8h6A2odq90aexLuZbA..";
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    string prueba = CShrapEncryption.DecryptString(id_departamento, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Departamento", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(id_departamento, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Provincias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PROVINCIA o_TGENM_PROVINCIA = new T_GENM_PROVINCIA();
                        o_TGENM_PROVINCIA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PROVINCIA.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);

                        //PARA LOS CONTACTOS
                        o_TGENM_PROVINCIA.XID_CPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GENM_PROVINCIA.Add(o_TGENM_PROVINCIA);
                    }

                    cn.Close();
                    return l_GENM_PROVINCIA;
                }
            }
        }
    }
}
