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
    public class T_GENM_INSPECTOR_PA_DA :BaseConexion
    {

        public List<T_GENM_INSPECTOR_PA> prd_lista_Inspectores()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_lista_Inspectores_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR_PA> l_GENM_INSPECTOR_PA = new List<T_GENM_INSPECTOR_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR_PA o_GENM_INSPECTOR_PA = new T_GENM_INSPECTOR_PA();
                        o_GENM_INSPECTOR_PA.XID_INSPECTOR_PA = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INSPECTOR_PA.DESC_INSPECTOR = dr["DESC_INSPECTOR"].ToString().Trim();

                        l_GENM_INSPECTOR_PA.Add(o_GENM_INSPECTOR_PA);
                    }

                    cn.Close();
                    return l_GENM_INSPECTOR_PA;
                }
            }
        }


        public List<T_GENM_INSPECTOR_PA> prd_lista_Inspectores2()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_lista_Inspectores_PA2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Lista_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR_PA> l_GENM_INSPECTOR_PA = new List<T_GENM_INSPECTOR_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR_PA o_GENM_INSPECTOR_PA = new T_GENM_INSPECTOR_PA();
                        o_GENM_INSPECTOR_PA.XID_INSPECTOR_PA = CShrapEncryption.EncryptString(dr["ID_INSPECTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_INSPECTOR_PA.DESC_INSPECTOR = dr["DESC_INSPECTOR"].ToString().Trim();

                        l_GENM_INSPECTOR_PA.Add(o_GENM_INSPECTOR_PA);
                    }

                    cn.Close();
                    return l_GENM_INSPECTOR_PA;
                }
            }
        }


    }
}
