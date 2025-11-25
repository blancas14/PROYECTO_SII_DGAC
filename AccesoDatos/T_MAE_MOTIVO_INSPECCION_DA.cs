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
    public class T_MAE_MOTIVO_INSPECCION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_MOTIVO_INSPECCION> prd_select_motivo_inspeccion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_lista_motivo_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Motivo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MOTIVO_INSPECCION> MotivoInspecciones = new List<T_MAE_MOTIVO_INSPECCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MOTIVO_INSPECCION o_MotivoInspeccion = new T_MAE_MOTIVO_INSPECCION();
                        o_MotivoInspeccion.ID_MOTIVO_INSPECCION = Convert.ToInt32(dr["ID_MOTIVO_INSPECCION"]);
                        o_MotivoInspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_MotivoInspeccion.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        MotivoInspecciones.Add(o_MotivoInspeccion);
                    }

                    cn.Close();
                    return MotivoInspecciones;
                }
            }
        }
    }
}
