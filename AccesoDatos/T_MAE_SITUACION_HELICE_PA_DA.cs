using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_SITUACION_HELICE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_SITUACION_HELICE_PA> prd_sel_situac_helice_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_situac_helice_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Parte_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SITUACION_HELICE_PA> l_MAE_SITUACION_HELICE = new List<T_MAE_SITUACION_HELICE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SITUACION_HELICE_PA o_TMAE_SITUACIONHELICE = new T_MAE_SITUACION_HELICE_PA();
                        o_TMAE_SITUACIONHELICE.XSITUACION_HELCIE_PA = CShrapEncryption.EncryptString(dr["ID_SITUACION_HELICE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TMAE_SITUACIONHELICE.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_MAE_SITUACION_HELICE.Add(o_TMAE_SITUACIONHELICE);
                    }

                    cn.Close();
                    return l_MAE_SITUACION_HELICE;

                }
            }
        }
    }
}
