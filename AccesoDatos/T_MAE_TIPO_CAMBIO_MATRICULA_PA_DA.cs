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
    public class T_MAE_TIPO_CAMBIO_MATRICULA_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        /*Permite listar el tipo de cambio de matrícula*/
        public List<T_MAE_TIPO_CAMBIO_MATRICULA_PA> prd_sel_tip_cambio_matricula()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_tip_cambio_matricula", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Cur_Tipo_Cambio_Matricula", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_CAMBIO_MATRICULA_PA> l_T_MAE_TIPO_CAMBIO_MATRICULA_PA = new List<T_MAE_TIPO_CAMBIO_MATRICULA_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_CAMBIO_MATRICULA_PA o_T_MAE_TIPO_CAMBIO_MATRICULA_PA = new T_MAE_TIPO_CAMBIO_MATRICULA_PA();
                        o_T_MAE_TIPO_CAMBIO_MATRICULA_PA.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_TIPO_CAMBIO_MATRICULA_PA.XTIPOCAMBIOMATRICULAPA = CShrapEncryption.EncryptString(dr["ID_TIPO_CAMBIO_MATRICULA_PA"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_TIPO_CAMBIO_MATRICULA_PA.Add(o_T_MAE_TIPO_CAMBIO_MATRICULA_PA);
                    }

                    cn.Close();
                    return l_T_MAE_TIPO_CAMBIO_MATRICULA_PA;
                }
            }
        }

    }
}
