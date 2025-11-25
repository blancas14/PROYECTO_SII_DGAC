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
    public class T_GENM_SOLICITUD_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar la solicitudes de la aeronave*/
        public List<T_GENM_SOLICITUD_AERONAVE_PA> prd_select_sol_aero_pa(int ID_TIPO_PARQUE_AEREO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_sol_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTipoParqueAereo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_PARQUE_AEREO;
                    cmd.Parameters.Add("Out_Cur_Solicitud", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SOLICITUD_AERONAVE_PA> l_GEND_POSICIONHELICESPA = new List<T_GENM_SOLICITUD_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SOLICITUD_AERONAVE_PA o_TGEND_POSICIONHELICESPA = new T_GENM_SOLICITUD_AERONAVE_PA();
                        o_TGEND_POSICIONHELICESPA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGEND_POSICIONHELICESPA.XSOLICITUD_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_SOLICITUD_AERONAVE_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_GEND_POSICIONHELICESPA.Add(o_TGEND_POSICIONHELICESPA);
                    }

                    cn.Close();
                    return l_GEND_POSICIONHELICESPA;
                }
            }
        }
    }
}
