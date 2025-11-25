$(document).ready(function () {
    $(window).load(function () {

    });

    $("#FEC_HECHO_INI").css("width", "100%").kendoDatePicker();
    $("#FEC_HECHO_FIN").css("width", "100%").kendoDatePicker();

    $("#FEC_HECHO_INI_ORIGEN_SOME").css("width", "100%").kendoDatePicker();
    $("#FEC_HECHO_FIN_ORIGEN_SOME").css("width", "100%").kendoDatePicker();

    /*REPORT 1*/
    $("#XID_TIPO_INFRACTOR_CONSULTA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_INFRACTOR",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_TIPO_INFRACTOR_CONSULTA").data("kendoComboBox").value()) != "" && $("#XID_TIPO_INFRACTOR_CONSULTA").data("kendoComboBox").value() != null) {
                    var data_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();

                    $.ajax({
                        datatype: 'json',
                        url: '/InfraccionAereo/GetInfractor',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Tipo_Infractor: data_tipo_infractor,
                            flg_aprobado: '1'
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                            } else {

                                console.log(data);

                                var l_T_MAE_INFRACTOR = data.l_T_MAE_INFRACTOR;
                                var cant = l_T_MAE_INFRACTOR.length;


                                var lObjeto = [];
                                var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                if (cant > 0) {
                                    lObjeto.push({
                                        value: 0,
                                        text: "TODOS"
                                    });

                                    $.each(l_T_MAE_INFRACTOR, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_INFRACTOR,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }



                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

                }
                else {
                    var lObjeto = [];
                    var multiselect = $("#l_Mae_Infractor").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);

                    var lObjeto1 = [];
                    var multiselect1 = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                    multiselect1.setDataSource(lObjeto1);
                    multiselect1.value([]);
                }

                var lObjeto1 = [];
                var multiselect1 = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                multiselect1.setDataSource(lObjeto1);
                multiselect1.value([]);
            }
        },
    });


    $("#l_Mae_Infractor").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {

            console.log($("#l_Mae_Infractor").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_Mae_Infractor").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
            if ($("#l_Mae_Infractor").data("kendoMultiSelect").value() != null && $("#l_Mae_Infractor").data("kendoMultiSelect").value() != "") {
                var id_Infractor = $("#l_Mae_Infractor").data("kendoMultiSelect").value().join();
                var data_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();

                $.ajax({
                    datatype: 'json',
                    url: '/InfraccionAereo/GetCategoria',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({
                        Id_Tipo_Infractor: data_tipo_infractor,
                        flg_aprobado: '1',
                        id_Infractor: id_Infractor
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorInfraccion", "ulListaInfraccion", data.errores);
                        } else {

                            console.log(data);

                            var l_T_MAE_TIPO_INFRACCION = data.l_T_MAE_TIPO_INFRACCION;
                            var cant = l_T_MAE_TIPO_INFRACCION.length;


                            var lObjeto = [];
                            var multiselect = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjeto);
                            multiselect.value([]);

                            if (cant > 0) {
                                lObjeto.push({
                                    value: 0,
                                    text: "TODOS"
                                });

                                $.each(l_T_MAE_TIPO_INFRACCION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_TIPO_INFRACCION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }



                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            }
            else {
                var lObjeto = [];
                var multiselect = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);
            }
        }
    });

    $("#l_T_Mae_Tipo_Infraccion").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        change: function (e) {

            console.log($("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().indexOf(0));
            if ($("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });

    $("#l_Mae_Tramite_Mesa").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#lMae_Ano_Tramite").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#lMae_Ano_Expediente").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ANO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    /*REPORT 2*/

    $("#l_Mae_Unidad_Organica").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RUTA_INFRACCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    /*REPORT 3*/

    $("#l_Mae_Unidad_Accion").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_UNIDAD_ACCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#l_Mae_Unidad_Organica_situacion").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_RUTA_INFRACCION",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            else {
                if ($.trim($("#l_Mae_Unidad_Organica_situacion").data("kendoComboBox").value()) != "" && $("#l_Mae_Unidad_Organica_situacion").data("kendoComboBox").value() != null) {

                    $.ajax({
                        dataType: "json",
                        url: "/BandejaInfraccion/ListarEstados",
                        data: {
                            XID_RUTA_INFRACCION: $("#l_Mae_Unidad_Organica_situacion").val()
                        },
                        success: function (data) {
                            var options = [{
                                XID_UNIDAD_ACCION: "",
                                DESCRIPCION: "[SELECCIONE]"
                            }];
                            $.each(data, function (i, item) {
                                var option = {
                                    XID_UNIDAD_ACCION: item.XID_UNIDAD_ACCION,
                                    DESCRIPCION: item.DESCRIPCION
                                }
                                options.push(option)
                            });

                            var select = $("#l_Mae_Unidad_Accion").data("kendoComboBox");
                            select.setDataSource(options);
                            select.value([]);
                        }
                    });

                }
                var options = [];
                var select = $("#l_Mae_Unidad_Accion").data("kendoComboBox");
                select.setDataSource(options);
                select.value([]);
            }

        }
    });


    //REPORT 1
    $("#bntViewRepor1").click(function () {
        fn_MostrarReporte1();
    });

    $("#bntExportReport1").click(function () {
        fn_ExportarReporte1();
    });

    //REPORT 3

    $("#bntViewRepor3").click(function () {
        fn_MostrarReporte3();
    });

    $("#bntExportReport3").click(function () {
        fn_ExportarReporte3();
    });


});



function  fn_ExportarReporte1()
{
    if (validaReporteReport1())
    {
        var id_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();
        console.log(id_tipo_infractor);

        var id_infractor = $("#l_Mae_Infractor").val();
        if (id_infractor == null) { id_infractor = "0"; }
        else { id_infractor = $("#l_Mae_Infractor").data("kendoMultiSelect").value().join(); }
        console.log(id_infractor);

        var cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").val();
        if (cat_infraccion == null) { cat_infraccion = "0"; }
        else { cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().join(); }
        console.log(cat_infraccion);

        var str_num_doc = $("#NUM_DOC_TRAMITE").val();
        if (str_num_doc == null) { str_num_doc = ""; }

        console.log(str_num_doc);

        var str_num_exp = $("#NUM_DOC_EXPEDIENTE").val();
        if (str_num_exp == null) { str_num_exp = ""; }

        console.log(str_num_exp);

        var strRuta = "ExportarReportJiacDetail?";


        strRuta += "id_tipo_infractor=" + id_tipo_infractor;
        strRuta += "&id_infractor=" + id_infractor;
        strRuta += "&cat_infraccion=" + cat_infraccion;
        strRuta += "&flg_aprobado=" + '1';
        strRuta += "&fec_hecho_ini=" + $("#FEC_HECHO_INI").val();
        strRuta += "&fec_hecho_fin=" + $("#FEC_HECHO_FIN").val();


        strRuta += "&Id_Tram_Mesa=" + $("#l_Mae_Tramite_Mesa").val();
        strRuta += "&num_Docu=" + str_num_doc;
        strRuta += "&I_Ano_Mesa=" + $("#lMae_Ano_Tramite").val();
        strRuta += "&num_Exp=" + str_num_exp;
        strRuta += "&I_Ano_Exp=" + $("#lMae_Ano_Expediente").val();
        console.log(strRuta);
        window.open(strRuta);
    }
}


function fn_MostrarReporte1() {
    if (validaReporteReport1())
    {
        var id_tipo_infractor = $("#XID_TIPO_INFRACTOR_CONSULTA").val();
        console.log(id_tipo_infractor);

        var id_infractor = $("#l_Mae_Infractor").val();
        if (id_infractor == null) { id_infractor = "0"; }
        else { id_infractor = $("#l_Mae_Infractor").data("kendoMultiSelect").value().join(); }
        console.log(id_infractor);

        var cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").val();
        if (cat_infraccion == null) { cat_infraccion = "0"; }
        else { cat_infraccion = $("#l_T_Mae_Tipo_Infraccion").data("kendoMultiSelect").value().join(); }
        console.log(cat_infraccion);

        var str_num_doc = $("#NUM_DOC_TRAMITE").val();
        if (str_num_doc == null) { str_num_doc = ""; }
        
        console.log(str_num_doc);

        var str_num_exp = $("#NUM_DOC_EXPEDIENTE").val();
        if (str_num_exp == null) { str_num_exp = ""; }

        console.log(str_num_exp);

        var STr_Ruta = "MostrarReportJiacDetail?";

        $.ajax({
            datatype: 'json',
            url: STr_Ruta,
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                id_tipo_infractor: id_tipo_infractor
                , id_infractor: id_infractor
                , cat_infraccion: cat_infraccion
                , flg_aprobado: '1'
                , fec_hecho_ini: $("#FEC_HECHO_INI").val()
                , fec_hecho_fin: $("#FEC_HECHO_FIN").val()
                , Id_Tram_Mesa: $("#l_Mae_Tramite_Mesa").val()
                , num_Docu: str_num_doc
                , I_Ano_Mesa: $("#lMae_Ano_Tramite").val()
                , num_Exp: str_num_exp
                , I_Ano_Exp: $("#lMae_Ano_Expediente").val()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report1").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });



    }
}

function validaReporteReport1() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FEC_HECHO_INI").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_HECHO_INI_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_HECHO_INI": [{ ErrorMessage: "Debe Ingresar la Feha Inicial" }] })
    }

    if ($("#FEC_HECHO_FIN").val().trim() == "") {
        flg = false;
        $('[aria-owns="FEC_HECHO_FIN_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_HECHO_FIN": [{ ErrorMessage: "Debe Ingresar la Fecha Final" }] })
    }

    if (flg) {
        $("#divErrorReport1").hide();
    }
    else {
        $("#divErrorReport1").html('<strong>No se puede buscar</strong><ul id="ulListaReport1"></ul>');
        errorAddJS("divErrorReport1", "ulListaReport1", objData)
    }

    return flg;
}


function fn_MostrarReporte3()
{
    if (validaReporteReport3()) {

        var id_Unidad_Organica=$("#l_Mae_Unidad_Organica_situacion").val();
        var id_Unidad_Accion = $("#l_Mae_Unidad_Accion").val();
        

        var STr_Ruta = "MostrarReportJiacSituacion?";

        $.ajax({
            datatype: 'json',
            url: STr_Ruta,
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                id_Unidad_Organica: id_Unidad_Organica
                , id_Unidad_Accion: id_Unidad_Accion
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                $("#div_Report3").html(data.resultado);

                desbloqObject();
            }

        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function validaReporteReport3()
{
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#l_Mae_Unidad_Organica_situacion").data("kendoComboBox").value() == null || $("#l_Mae_Unidad_Organica_situacion").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_Mae_Unidad_Organica_situacion_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_Mae_Unidad_Organica_situacion": [{ ErrorMessage: "Debe seleccionar una Unidad Orgánica" }] })
    }

    if ($("#l_Mae_Unidad_Accion").data("kendoComboBox").value() == null || $("#l_Mae_Unidad_Accion").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="l_Mae_Unidad_Accion_listbox"]').parents("span").addClass("valError");
        objData.push({ "l_Mae_Unidad_Accion": [{ ErrorMessage: "Debe seleccionar una Acción" }] })
    }

    if (flg) {
        $("#divErrorReport3").hide();
    }
    else {
        $("#divErrorReport3").html('<strong>No se puede buscar</strong><ul id="ulListaReport3"></ul>');
        errorAddJS("divErrorReport3", "ulListaReport3", objData)
    }

    return flg;
}

function fn_ExportarReporte3() {
    if (validaReporteReport3()) {

        var id_Unidad_Organica = $("#l_Mae_Unidad_Organica_situacion").val();
        var id_Unidad_Accion = $("#l_Mae_Unidad_Accion").val();

        var strRuta = "ExportReportJiacSituacion?";

        strRuta += "id_Unidad_Organica=" + id_Unidad_Organica;
        strRuta += "&id_Unidad_Accion=" + id_Unidad_Accion;

        console.log(strRuta);
        window.open(strRuta);
    }
}