using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_DASHBOARD_SSP_DA : BaseConexion
    {
        public BEDashboardSSP prd_rpt_filtro_aga()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_filtro_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeropuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Aerodromo.OACI = DataUtil.ObjectToStringTryParse(dr["DESC_OACI"]);
                        o_Aerodromo.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_T_Persona_Juridica = l_Empresa;
                    o_Genm_Reporte.l_T_Aerodromo = l_Aerodromo;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_tipo_suceso_aga(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_tipo_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_ANOS.Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_TITULOS_SUCESOS.Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL_TITULO_SUCESO"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_sub_tipo_suceso_aga(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_sub_tipo_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_ANOS.Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_TITULOS_SUCESOS.Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Sub_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    List<T_MAE_TITULO_SUCESO_NO> l_Sub_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.ID_TITULO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_ORIGEN"]);
                        l_Sub_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_Suceso = l_Suceso;
                    o_Genm_Reporte.l_T_Sub_Titulo_Suceso = l_Sub_Tipo_Suceso;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_anio_tipo_suceso_aga(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_anio_tipo_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_ANOS.Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_TITULOS_SUCESOS.Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        l_Ano.Add(o_Ano);
                    }

                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_Suceso = l_Suceso;
                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }
        public BEDashboardSSP prd_rpt_totales_suceso_aga(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_totales_suceso_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_ANOS.Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = objData.XID_TITULOS_SUCESOS.Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("Out_Cur_Total", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Data = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Data = new BEDashboardSSP();
                        o_Data.TOTAL = DataUtil.ObjectToInt(dr["TOTAL"]);
                    }

                    cn.Close();

                    return o_Data;
                }
            }
        }
        public BEDashboardSSP prd_rpt_general_aga(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_general_aga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ANOS).Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Titulo_Suceso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_TITULOS_SUCESOS).Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("In_Id_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_EMPRESAS).Equals(string.Empty) ? "0" : objData.XID_EMPRESAS;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_AEROPUERTOS).Equals(string.Empty) ? "0" : objData.XID_AEROPUERTOS;
                    cmd.Parameters.Add("Out_Cant_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Sub_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Suceso_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Total", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso_Cant = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.TOTAL = DataUtil.ObjectToIntTryParse(dr["TOTAL_TITULO_SUCESO"]);
                        l_Tipo_Suceso_Cant.Add(o_Tipo_Suceso);
                    }

                    o_Genm_Reporte.l_T_Titulo_Suceso_Cant = l_Tipo_Suceso_Cant;

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    List<T_MAE_TITULO_SUCESO_NO> l_Sub_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.ID_TITULO_ORIGEN = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_ORIGEN"]);
                        l_Sub_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_Suceso = l_Suceso;
                    o_Genm_Reporte.l_T_Sub_Titulo_Suceso = l_Sub_Tipo_Suceso;

                    List<T_GENM_SUCESO_NO> l_Suceso_Ano = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        l_Suceso_Ano.Add(o_Suceso);
                    }

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["ANIO_GENERADO"]);
                        l_Ano.Add(o_Ano);
                    }

                    o_Genm_Reporte.l_Suceso_Ano = l_Suceso_Ano;
                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        o_Genm_Reporte.TOTAL = DataUtil.ObjectToInt(dr["TOTAL"]);
                    }

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_filtro_ibis()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_filtro_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeropuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }
                                        
                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Aerodromo.OACI = DataUtil.ObjectToStringTryParse(dr["DESC_OACI"]);
                        o_Aerodromo.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Persona_Juridica = l_Empresa;
                    o_Genm_Reporte.l_T_Aerodromo = l_Aerodromo;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_general_ibis(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_general_ibis", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ANOS).Equals(string.Empty) ? "0" : objData.XID_ANOS;                    
                    cmd.Parameters.Add("In_Id_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_EMPRESAS).Equals(string.Empty) ? "0" : objData.XID_EMPRESAS;
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_AEROPUERTOS).Equals(string.Empty) ? "0" : objData.XID_AEROPUERTOS;
                    cmd.Parameters.Add("Out_Cursor_Data", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tamano_Ave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ave_Observada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ave_Golpeada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Especie_Ave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Suceso.DESC_OACI = DataUtil.ObjectToStringTryParse(dr["DESC_OACI"]);
                        o_Suceso.DESC_TAMANO_AVE = DataUtil.ObjectToStringTryParse(dr["DESC_TAMANO_AVE"]);
                        o_Suceso.DESC_AVE_OBSERVADA = DataUtil.ObjectToStringTryParse(dr["DESC_AVE_OBSERVADA"]);
                        o_Suceso.DESC_AVE_GOLPEADA = DataUtil.ObjectToStringTryParse(dr["DESC_AVE_GOLPEADA"]);
                        o_Suceso.DESC_ESPECIE_AVE = DataUtil.ObjectToStringTryParse(dr["DESC_ESPECIE_AVE"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    List<T_MAE_TAMANO_AVE> l_Tamano_Ave = new List<T_MAE_TAMANO_AVE>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TAMANO_AVE o_Tamano_Ave = new T_MAE_TAMANO_AVE();
                        o_Tamano_Ave.ID_TAMANO_AVE = DataUtil.ObjectToIntTryParse(dr["ID_TAMANO_AVE"]);
                        o_Tamano_Ave.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tamano_Ave.Add(o_Tamano_Ave);
                    }

                    List<T_MAE_AVE_OBSERVADA> l_Ave_Observada = new List<T_MAE_AVE_OBSERVADA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_AVE_OBSERVADA o_Ave_Observada = new T_MAE_AVE_OBSERVADA();
                        o_Ave_Observada.ID_AVE_OBSERVADA = DataUtil.ObjectToIntTryParse(dr["ID_AVE_OBSERVADA"]);
                        o_Ave_Observada.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ave_Observada.Add(o_Ave_Observada);
                    }

                    List<T_MAE_AVE_GOLPEADA> l_Ave_Golpeada = new List<T_MAE_AVE_GOLPEADA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AVE_GOLPEADA o_Ave_Golpeada = new T_MAE_AVE_GOLPEADA();
                        o_Ave_Golpeada.ID_AVE_GOLPEADA = DataUtil.ObjectToIntTryParse(dr["ID_AVE_GOLPEADA"]);
                        o_Ave_Golpeada.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ave_Golpeada.Add(o_Ave_Golpeada);
                    }

                    List<T_MAE_ESPECIE_AVE> l_Especie_Ave = new List<T_MAE_ESPECIE_AVE>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_ESPECIE_AVE o_Especie_Ave = new T_MAE_ESPECIE_AVE();
                        o_Especie_Ave.ID_ESPECIE_AVE = DataUtil.ObjectToIntTryParse(dr["ID_ESPECIE_AVE"]);
                        o_Especie_Ave.NOMBRE_COMUN = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMUN"]);
                        l_Especie_Ave.Add(o_Especie_Ave);
                    }

                    o_Genm_Reporte.l_Suceso = l_Suceso;
                    o_Genm_Reporte.l_T_Mae_Tamano_Ave = l_Tamano_Ave;
                    o_Genm_Reporte.l_T_Mae_Ave_Observada = l_Ave_Observada;
                    o_Genm_Reporte.l_T_Mae_Ave_Golpeada = l_Ave_Golpeada;
                    o_Genm_Reporte.l_T_Mae_Especie_Ave = l_Especie_Ave;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_filtro_ops()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_filtro_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeropuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Servicio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }

                    List<T_MAE_AERODROMO> l_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESC_AERODROMO"]);
                        o_Aerodromo.OACI = DataUtil.ObjectToStringTryParse(dr["DESC_OACI"]);
                        o_Aerodromo.XCIUDAD = DataUtil.ObjectToStringTryParse(dr["DESC_CIUDAD"]);
                        l_Aerodromo.Add(o_Aerodromo);
                    }

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }

                    List<T_MAE_TIPO_SERVICIO_SSP> l_Tipo_Servicio = new List<T_MAE_TIPO_SERVICIO_SSP>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_SERVICIO_SSP o_Tipo_Servicio = new T_MAE_TIPO_SERVICIO_SSP();
                        o_Tipo_Servicio.ID_TIPO_SERVICIO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_SSP"]);
                        o_Tipo_Servicio.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Servicio.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Servicio.Add(o_Tipo_Servicio);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_T_Persona_Juridica = l_Empresa;
                    o_Genm_Reporte.l_T_Aerodromo = l_Aerodromo;
                    o_Genm_Reporte.l_T_Mae_Fase_Vuelo = l_Fase_Vuelo;
                    o_Genm_Reporte.l_T_Mae_Tipo_Servicio = l_Tipo_Servicio;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_filtro_ids(int Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_filtro_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Giro;
                    cmd.Parameters.Add("Out_Cur_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Suceso", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Fase_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ata", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_ANO> l_Ano = new List<T_MAE_ANO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ANO o_Ano = new T_MAE_ANO();
                        o_Ano.ID_ANO = DataUtil.ObjectToIntTryParse(dr["ID_ANO"]);
                        o_Ano.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Ano.Add(o_Ano);
                    }

                    List<T_MAE_TITULO_SUCESO_NO> l_Tipo_Suceso = new List<T_MAE_TITULO_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TITULO_SUCESO_NO o_Tipo_Suceso = new T_MAE_TITULO_SUCESO_NO();
                        o_Tipo_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Tipo_Suceso.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Tipo_Suceso.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Tipo_Suceso.Add(o_Tipo_Suceso);
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_Empresa = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Empresa = new T_GENM_PERSONA_JURIDICA();
                        o_Empresa.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Empresa.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_Empresa.Add(o_Empresa);
                    }

                    List<T_MAE_FASE_VUELO> l_Fase_Vuelo = new List<T_MAE_FASE_VUELO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_FASE_VUELO o_Fase_Vuelo = new T_MAE_FASE_VUELO();
                        o_Fase_Vuelo.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Fase_Vuelo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Fase_Vuelo.Add(o_Fase_Vuelo);
                    }

                    List<T_MAE_CODIGO_ATA> l_Codigo_Ata = new List<T_MAE_CODIGO_ATA>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_CODIGO_ATA o_Codigo_Ata = new T_MAE_CODIGO_ATA();
                        o_Codigo_Ata.ID_CODIGO_ATA = DataUtil.ObjectToIntTryParse(dr["ID_CODIGO_ATA"]);
                        o_Codigo_Ata.DESCRIPCION_SPANISH = DataUtil.ObjectToStringTryParse(dr["CODIGO_ATA"]);
                        o_Codigo_Ata.ABREVIATURA = DataUtil.ObjectToStringTryParse(dr["ABREVIATURA"]);
                        l_Codigo_Ata.Add(o_Codigo_Ata);
                    }

                    o_Genm_Reporte.l_T_Mae_Ano = l_Ano;
                    o_Genm_Reporte.l_T_Titulo_Suceso = l_Tipo_Suceso;
                    o_Genm_Reporte.l_T_Persona_Juridica = l_Empresa;
                    o_Genm_Reporte.l_T_Mae_Fase_Vuelo = l_Fase_Vuelo;
                    o_Genm_Reporte.l_T_Mae_Codigo_Ata = l_Codigo_Ata;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_general_ops(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_general_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ANOS).Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_EMPRESAS).Equals(string.Empty) ? "0" : objData.XID_EMPRESAS;
                    cmd.Parameters.Add("In_Oaci", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_AEROPUERTOS).Equals(string.Empty) ? "0" : objData.XID_AEROPUERTOS;
                    cmd.Parameters.Add("In_Id_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_TITULOS_SUCESOS).Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("In_Id_Tipo_Servicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_TIPO_SERVICIOS).Equals(string.Empty) ? "0" : objData.XID_TIPO_SERVICIOS;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_FASE_VUELOS).Equals(string.Empty) ? "0" : objData.XID_FASE_VUELOS;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_Suceso.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Suceso.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["DESC_TITULO"]);
                        o_Suceso.MATRICULA = DataUtil.ObjectToStringTryParse(dr["MATRICULA"]);
                        o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Suceso.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Suceso.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Suceso.ID_TIPO_SERVICIO_SSP = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SERVICIO_SSP"]);
                        o_Suceso.DESC_TIPO_SERVICIO = DataUtil.ObjectToStringTryParse(dr["DESC_TIPO_SERVICIO"]);
                        o_Suceso.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    o_Genm_Reporte.l_Suceso = l_Suceso;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

        public BEDashboardSSP prd_rpt_general_ids(BEDashboardSSP objData)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DASHBOARD_SSP.prd_rpt_general_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = objData.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_ANOS).Equals(string.Empty) ? "0" : objData.XID_ANOS;
                    cmd.Parameters.Add("In_Id_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_EMPRESAS).Equals(string.Empty) ? "0" : objData.XID_EMPRESAS;
                    cmd.Parameters.Add("In_Id_Titulo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_TITULOS_SUCESOS).Equals(string.Empty) ? "0" : objData.XID_TITULOS_SUCESOS;
                    cmd.Parameters.Add("In_Id_Codigo_Ata", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_CODIGO_ATAS).Equals(string.Empty) ? "0" : objData.XID_CODIGO_ATAS;
                    cmd.Parameters.Add("In_Id_Fase_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(objData.XID_FASE_VUELOS).Equals(string.Empty) ? "0" : objData.XID_FASE_VUELOS;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    BEDashboardSSP o_Genm_Reporte = new BEDashboardSSP();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_SUCESO_NO> l_Suceso = new List<T_GENM_SUCESO_NO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SUCESO_NO o_Suceso = new T_GENM_SUCESO_NO();
                        o_Suceso.DESC_ANIO = DataUtil.ObjectToStringTryParse(dr["DESC_ANO"]);
                        o_Suceso.ID_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_SUCESO_NO"]);
                        o_Suceso.ID_TIPO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_SUCESO_NO"]);
                        o_Suceso.ID_TITULO_SUCESO_NO = DataUtil.ObjectToIntTryParse(dr["ID_TITULO_SUCESO_NO"]);
                        o_Suceso.DESC_TITULO = DataUtil.ObjectToStringTryParse(dr["DESC_TITULO"]);
                        o_Suceso.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_Suceso.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Suceso.ID_FASE_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_FASE_VUELO"]);
                        o_Suceso.DESC_FASE_VUELO = DataUtil.ObjectToStringTryParse(dr["DESC_FASE_VUELO"]);
                        o_Suceso.ID_CODIGO_ATA = DataUtil.ObjectToIntTryParse(dr["ID_CODIGO_ATA"]);
                        o_Suceso.DESC_CODIGO_ATA = DataUtil.ObjectToStringTryParse(dr["DESC_CODIGO_ATA"]);
                        o_Suceso.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]);
                        l_Suceso.Add(o_Suceso);
                    }

                    o_Genm_Reporte.l_Suceso = l_Suceso;

                    cn.Close();
                    return o_Genm_Reporte;
                }
            }
        }

    }
}
