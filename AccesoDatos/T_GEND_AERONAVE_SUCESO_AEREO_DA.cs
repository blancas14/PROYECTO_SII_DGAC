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
    public class T_GEND_AERONAVE_SUCESO_AEREO_DA : BaseConexion
    {
        public T_GEND_AERONAVE_SUCESO_AEREO prd_get_aeronave_suceso(string MATRICULA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_GET_AERONAVE_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = MATRICULA;
                    cmd.Parameters.Add("Out_Cur_Aeronave_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_AERONAVE_SUCESO_AEREO oGendAeronaveSuceso = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oGendAeronaveSuceso = new T_GEND_AERONAVE_SUCESO_AEREO();
                        oGendAeronaveSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        oGendAeronaveSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        oGendAeronaveSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO_TIPO_AERONAVE"]);
                        oGendAeronaveSuceso.NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]);
                        oGendAeronaveSuceso.FECHA_FABRICACION = DataUtil.ObjectToString(dr["FECHA_FABRICACION"]);
                        oGendAeronaveSuceso.PESO_AERONAVE = DataUtil.ObjectToString(dr["PESO_BASICO_VACIO"]);
                        oGendAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        oGendAeronaveSuceso.EXPLOTADOR_ARRENDADOR = String.Empty;
                    }

                    cn.Close();

                    return oGendAeronaveSuceso;
                }
            }
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_matricula_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_MATRICULA_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Matricula_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AERONAVE_SUCESO_AEREO> lGendMatriculaSuceso = new List<T_GEND_AERONAVE_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AERONAVE_SUCESO_AEREO oGendMatriculaSuceso = new T_GEND_AERONAVE_SUCESO_AEREO();
                        oGendMatriculaSuceso.MATRICULA = DataUtil.ObjectToString(dr["MATRICULA"]);
                        lGendMatriculaSuceso.Add(oGendMatriculaSuceso);
                    }

                    cn.Close();

                    return lGendMatriculaSuceso;
                }
            }
        }    

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_propietario_aeronave_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_PROP_AERONAV_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Prop_Aeronave_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AERONAVE_SUCESO_AEREO> lGendPropietarioAeronaveSuceso = new List<T_GEND_AERONAVE_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AERONAVE_SUCESO_AEREO oGendPropietarioAeronaveSuceso = new T_GEND_AERONAVE_SUCESO_AEREO();
                        oGendPropietarioAeronaveSuceso.PROPIETARIO_AERONAVE = DataUtil.ObjectToString(dr["PROPIETARIO_AERONAVE"]);
                        lGendPropietarioAeronaveSuceso.Add(oGendPropietarioAeronaveSuceso);
                    }

                    cn.Close();

                    return lGendPropietarioAeronaveSuceso;
                }
            }
        }

        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_fabricante_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_FABRICANTE_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Fabricante_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AERONAVE_SUCESO_AEREO> lGendFabricanteSuceso = new List<T_GEND_AERONAVE_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AERONAVE_SUCESO_AEREO oGendFabricanteSuceso = new T_GEND_AERONAVE_SUCESO_AEREO();
                        oGendFabricanteSuceso.FABRICANTE = DataUtil.ObjectToString(dr["FABRICANTE"]);
                        lGendFabricanteSuceso.Add(oGendFabricanteSuceso);
                    }

                    cn.Close();

                    return lGendFabricanteSuceso;
                }
            }
        }
        public List<T_GEND_AERONAVE_SUCESO_AEREO> prd_select_modelo_suceso()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_MODELO_SUCESO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Modelo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_AERONAVE_SUCESO_AEREO> lGendModeloSuceso = new List<T_GEND_AERONAVE_SUCESO_AEREO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_AERONAVE_SUCESO_AEREO oGendModeloSuceso = new T_GEND_AERONAVE_SUCESO_AEREO();
                        oGendModeloSuceso.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        lGendModeloSuceso.Add(oGendModeloSuceso);
                    }

                    cn.Close();

                    return lGendModeloSuceso;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CIAA.PRD_SELECT_PERSONA_JURIDICA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> lGenmPersonaJuridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA oGenmPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        oGenmPersonaJuridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        oGenmPersonaJuridica.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        lGenmPersonaJuridica.Add(oGenmPersonaJuridica);
                    }

                    cn.Close();

                    return lGenmPersonaJuridica;
                }
            }
        }
    }
}
