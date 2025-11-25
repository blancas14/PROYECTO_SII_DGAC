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
    public class T_GEND_POS_HC_ROTOR_COLA_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_POS_HC_ROTOR_COLA_PA> prd_select_hc_rotor_cola()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_hc_rotor_cola", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Posicionhcrotorcola", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_POS_HC_ROTOR_COLA_PA> l_GEND_POSICIONHELICESPA = new List<T_GEND_POS_HC_ROTOR_COLA_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_POS_HC_ROTOR_COLA_PA o_TGEND_POSICIONHELICESPA = new T_GEND_POS_HC_ROTOR_COLA_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XPOS_HC_ROTOR_COLA_PA = CShrapEncryption.EncryptString(dr["ID_POS_HC_ROTOR_COLA_PA"].ToString().Trim(), VariablesWeb.AuthKey);

                        l_GEND_POSICIONHELICESPA.Add(o_TGEND_POSICIONHELICESPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICESPA;
                }
            }
        }
    }
}
