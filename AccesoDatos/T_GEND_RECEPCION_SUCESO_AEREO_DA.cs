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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_RECEPCION_SUCESO_AEREO_DA : BaseConexion
    {
        public List<T_GEND_RECEPCION_SUCESO_AEREO> prd_sel_recepcion_suceso_aereo(string XID_SUCESO_AEREO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SEL_RECEPCION_SUCESO_AEREO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Suceso_Aereo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_SUCESO_AEREO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Recepcion_Suceso_Aereo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_RECEPCION_SUCESO_AEREO> lGendRecepcionSucesoAereo = new List<T_GEND_RECEPCION_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_RECEPCION_SUCESO_AEREO oGendRecepcionSucesoAereo = new T_GEND_RECEPCION_SUCESO_AEREO();
                        oGendRecepcionSucesoAereo.XID_RECEPCION_SUCESO_AEREO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RECEPCION_SUCESO_AEREO"]), VariablesWeb.AuthKey);
                        oGendRecepcionSucesoAereo.NOMBRE = DataUtil.ObjectToString(dr["NOMBRE"]);
                        oGendRecepcionSucesoAereo.CARGO_OPERADOR = DataUtil.ObjectToString(dr["CARGO_OPERADOR"]);
                        oGendRecepcionSucesoAereo.EMAIL = DataUtil.ObjectToString(dr["EMAIL"]);
                        oGendRecepcionSucesoAereo.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        lGendRecepcionSucesoAereo.Add(oGendRecepcionSucesoAereo);
                    }

                    cn.Close();

                    return lGendRecepcionSucesoAereo;
                }
            }
        }
    }
}
