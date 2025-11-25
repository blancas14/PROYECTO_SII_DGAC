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
    public class T_GEND_PILOTO_SUCESO_AEREO_DA : BaseConexion
    {
        public List<T_MAE_TIPO_LICENCIA> prd_select_tipo_licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_TIPO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> lMaeTipoLicencia = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LICENCIA oMaeTipoLicencia = new T_MAE_TIPO_LICENCIA();
                        oMaeTipoLicencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        oMaeTipoLicencia.DESCRIPCION_ESPANOL = DataUtil.ObjectToString(dr["DESCRIPCION_ESPANOL"]);
                        lMaeTipoLicencia.Add(oMaeTipoLicencia);
                    }

                    cn.Close();

                    return lMaeTipoLicencia;
                }
            }
        }

        public List<T_GEND_PILOTO_SUCESO_AEREO> prd_autocomplete_nro_licencia(string NRO_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_AUTOCOMPLETE_NRO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_LICENCIA;
                    cmd.Parameters.Add("Out_Cur_No_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PILOTO_SUCESO_AEREO> lGendPilotoSucesoAereo = new List<T_GEND_PILOTO_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PILOTO_SUCESO_AEREO oGendPilotoSucesoAereo = new T_GEND_PILOTO_SUCESO_AEREO();
                        oGendPilotoSucesoAereo.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), VariablesWeb.AuthKey);
                        oGendPilotoSucesoAereo.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        lGendPilotoSucesoAereo.Add(oGendPilotoSucesoAereo);
                    }

                    cn.Close();

                    return lGendPilotoSucesoAereo;
                }
            }
        }

        public T_GEND_PILOTO_SUCESO_AEREO prd_get_piloto_suceso(string XID_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_PILOTO_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Piloto_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_PILOTO_SUCESO_AEREO oGendPilotoSucesoAereo = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGendPilotoSucesoAereo = new T_GEND_PILOTO_SUCESO_AEREO();
                        oGendPilotoSucesoAereo.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), VariablesWeb.AuthKey);
                        oGendPilotoSucesoAereo.XID_NACIONALIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NACIONALIDAD"]), VariablesWeb.AuthKey);
                        oGendPilotoSucesoAereo.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        oGendPilotoSucesoAereo.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        oGendPilotoSucesoAereo.TIPO_LICENCIA = DataUtil.ObjectToString(dr["TIPO_LICENCIA"]);
                        oGendPilotoSucesoAereo.HABILITACIONES = DataUtil.ObjectToString(dr["HABILITACIONES"]);
                        oGendPilotoSucesoAereo.NACIONALIDAD = DataUtil.ObjectToString(dr["NACIONALIDAD"]);
                    }

                    cn.Close();

                    return oGendPilotoSucesoAereo;
                }
            }
        }

        public List<T_MAE_NACIONALIDAD> prd_select_nacionalidad()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_NACIONALIDAD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Nacionalidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_NACIONALIDAD> lMaeNacionalidad = new List<T_MAE_NACIONALIDAD>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_NACIONALIDAD oMaeNacionalidad = new T_MAE_NACIONALIDAD();
                        oMaeNacionalidad.XID_NACIONALIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NACIONALIDAD"]), VariablesWeb.AuthKey);
                        oMaeNacionalidad.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        lMaeNacionalidad.Add(oMaeNacionalidad);
                    }

                    cn.Close();

                    return lMaeNacionalidad;
                }
            }
        }
    }
}
