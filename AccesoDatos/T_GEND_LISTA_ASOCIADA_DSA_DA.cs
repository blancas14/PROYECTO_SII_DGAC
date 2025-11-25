using AccesoDatos.Base;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccesoDatos
{
    public class T_GEND_LISTA_ASOCIADA_DSA_DA : BaseConexion
    {
        public List<T_GEND_LISTA_ASOCIADA_DSA> prd_lista_verificacion_dsa(int ID_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_lista_verificacion_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CT;
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_LISTA_ASOCIADA_DSA> o_Lista = new List<T_GEND_LISTA_ASOCIADA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_LISTA_ASOCIADA_DSA Lista_Verificacion = new T_GEND_LISTA_ASOCIADA_DSA();
                        Lista_Verificacion.ID_LISTA_ANTERIOR = Convert.ToInt32(dr["ID_LISTA_VERIFICACION_DSA"]);
                        Lista_Verificacion.DESCRIPCION_LISTA_ANTERIOR = dr["DESCRIPCION"].ToString();
                        o_Lista.Add(Lista_Verificacion);
                    }

                    cn.Close();
                    return o_Lista;
                }
            }
        }
    }
}
