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

namespace AccesoDatos
{
    public class T_GEND_DIREC_COORDI_DA : BaseConexion
    {
        public T_GEND_DIREC_COORDI prd_lista_encargado(int Id_Trabajador, int Id_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_lista_encargado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Trabajador", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Trabajador);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Ano);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_DIREC_COORDI obj = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj = new T_GEND_DIREC_COORDI();
                        obj.ID_ANO = 0;
                        obj.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_COORDINACION_TECNICA_RRHH"]);
                        obj.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(dr["ID_DIRECCION_MTC_RRHH"]);
                        obj.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        obj.ID_TRABAJADOR = DataUtil.ObjectToIntTryParse(dr["ID_TRABAJADOR"]);
                        obj.FLG_CT = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CT"].ToString().Trim()));
                        obj.FLG_DIRECTOR = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DIRECTOR"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj;

                }
            }
        }
    }
}
