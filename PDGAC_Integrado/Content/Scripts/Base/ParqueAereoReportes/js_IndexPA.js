$(document).ready(function () {

    $(window).load(function () {


        $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/PersonaNatural/CargarProvincia',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XDEPARTAMENTO: $.trim($("#XDEPARTAMENTO").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                var l_GENM_PROVINCIA = data.l_GENM_PROVINCIA;


                                $("#XPROVINCIA").data("kendoComboBox").value("");
                                $("#XPROVINCIA").data("kendoComboBox").text("");
                                $("#XPROVINCIA").data("kendoComboBox").setDataSource();

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_GENM_PROVINCIA, function (index, value) {
                                    var Objeto = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);

                                //Distrito
                                var lObjetoDistrito = [];
                                var combodistrito = $("#XDISTRITO").data("kendoComboBox");
                                combodistrito.setDataSource(lObjetoDistrito);
                                combodistrito.value([]);

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });


                    }
                }
            }
        });


        $("#XPROVINCIA").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {
                    if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {

                        $.ajax({
                            datatype: 'json',
                            url: '/PersonaNatural/CargarDistrito',
                            type: 'POST',
                            contentType: "application/json",
                            data: JSON.stringify({
                                XPROVINCIA: $.trim($("#XPROVINCIA").data("kendoComboBox").value())
                            }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                var l_GENM_DISTRITO = data.l_GENM_DISTRITO;

                                $("#XDISTRITO").data("kendoComboBox").value("");
                                $("#XDISTRITO").data("kendoComboBox").text("");
                                $("#XDISTRITO").data("kendoComboBox").setDataSource();

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_GENM_DISTRITO, function (index, value) {
                                    var Objeto = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });

                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);

                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            desbloqObject();
                        });


                    }
                }
            }
        });

        $("#XDISTRITO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        var tiporeporte = $("#TIPOREPORTE").val();

        $("#l_T_Genm_Persona_Juridica_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                //console.log($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().indexOf("0"));
                //console.log($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value());
                if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Tipo_Aeronave_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Tipo_Servicio_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Situacion_Aeronave_Id").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#l_T_Mae_Situacion_Aeronave_Id2").kendoMultiSelect({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {
                if ($("#l_T_Mae_Situacion_Aeronave_Id2").data("kendoMultiSelect").value().indexOf("0") >= 0) {

                    this.value([0]);
                }
            }
        });

        $("#TIPOREPORTE").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {


                    if ($("#TIPOREPORTE").data("kendoComboBox").value() == 6) {
                        $("#MATRICULA").toggleDisable();
                        $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").enable(false);
                        $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").enable(false);
                    } else {
                        $("#MATRICULA").toggleEnable();
                        $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").enable();
                        $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").enable();
                    }
                }
            }
        });

        $("#l_T_Mae_Ano_Id").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Mae_Mes_Id").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO2").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES2").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $(".ComboBox").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XANO3").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES3").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $("#XANO4").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XMES4").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


    });



    $("#btnGenerarReporteGeneralPA").click(function () {
        fn_MostrarReporteAdminPA();
    });

    $("#btnGenerarReporteUbigeo").click(function () {
        fn_MostrarReporteAdminPA2();
    });

    $("#btnGenerarReporte3").click(function () {
        fn_MostrarReporteAdminPA3();
    });

    $("#btnGenerarReporte4").click(function () {
        fn_MostrarReporteAdminPA4();
    });

});


function fn_MostrarReporteAdminPA4() {

    if (validaReporteGeneralPA4()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin4',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                ano: $("#XANO4").data("kendoComboBox").value(),
                mes: $("#XMES4").data("kendoComboBox").value(),
                estado_aeronave: $.trim($("#l_T_Mae_Situacion_Aeronave_Id2").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte4", "ulListaErrorReporte4", data.errores);

                } else {
                    $("#ajaxDiv4").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "&FLG_EXPORT=0' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}


function fn_MostrarReporteAdminPA3() {

    if (validaReporteGeneralPA3()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin3',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                t_origen: $.trim($("#TIPO_ORIGEN").data("kendoComboBox").value()),
                ano: $("#XANO3").data("kendoComboBox").value(),
                mes: $("#XMES3").data("kendoComboBox").value()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte3", "ulListaErrorReporte3", data.errores);

                } else {
                    $("#ajaxDiv3").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "&FLG_EXPORT=0' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function fn_MostrarReporteAdminPA2() {

    if (validaReporteGeneralPA2()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin2',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                departamento: $.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()),
                provincia: $.trim($("#XPROVINCIA").data("kendoComboBox").value()),
                distrito: $.trim($("#XDISTRITO").data("kendoComboBox").value()),
                ano: $("#XANO2").data("kendoComboBox").value(),
                mes: $("#XMES2").data("kendoComboBox").value()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte2", "ulListaErrorReporte2", data.errores);

                } else {
                    $("#ajaxDiv2").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "&FLG_EXPORT=0' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }
}

function fn_MostrarReporteAdminPA() {

    if (validaReporteGeneralPA()) {


        $.ajax({
            datatype: 'json',
            url: '/ParqueAereoReportes/RptParqueAereoAdmin',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                matricula: $("#MATRICULA").val(),
                persona_juridica: $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value().join(),
                tipo_aeronave: $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value().join(),
                tipo_servicio: $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value().join(),
                estado_aeronave: $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value().join(),
                tipo_reporte: $("#TIPOREPORTE").data("kendoComboBox").value(),
                ano: $("#l_T_Mae_Ano_Id").data("kendoComboBox").value(),
                mes: $("#l_T_Mae_Mes_Id").data("kendoComboBox").value()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    errorAddModelo("divErrorReporte1", "ulListaErrorReporte1", data.errores);

                } else {
                    $("#ajaxDiv").html("<iframe src='/Content/Reporte/rptInterface.aspx?NOMREPORT=" + data.beReporte + "&FLG_EXPORT=0' style='width: 100%; height: 100vh; border: thin;'></iframe>");
                    //$("#reporteAsociado").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 500px;" type="application/pdf"></object>');
                    //ViewReport("reporteAsociado", data.beReporte);
                    //$("#reporteAsociado").html(data.beReporte);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });


        console.log('Exito!!!!');
    }
}

function validaReporteGeneralPA2() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar un departamento" }] })
    }
    if ($("#XANO2").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO2_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO2": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if (flg) {
        $("#divErrorReporte2").hide();
    }
    else {
        $("#divErrorReporte2").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte2"></ul>');
        errorAddJS("divErrorReporte2", "ulListaErrorReporte2", objData)
    }

    return flg;

}


function validaReporteGeneralPA3() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TIPO_ORIGEN").data("kendoComboBox").value() == null || $("#TIPO_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="TIPO_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "TIPO_ORIGEN": [{ ErrorMessage: "Debe seleccionar un Origen" }] })
    }
    if ($("#XANO3").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO3_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO3": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }


    if (flg) {
        $("#divErrorReporte3").hide();
    }
    else {
        $("#divErrorReporte3").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte3"></ul>');
        errorAddJS("divErrorReporte3", "ulListaErrorReporte3", objData)
    }

    return flg;

}

function validaReporteGeneralPA4() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XANO4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO4_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO4": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XMES4").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XMES4_listbox"]').parents("span").addClass("valError");
        objData.push({ "XMES4": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }


    if (flg) {
        $("#divErrorReporte4").hide();
    }
    else {
        $("#divErrorReporte4").html('<strong>No se puede Mostrar el Reporte</strong><ul id="ulListaErrorReporte4"></ul>');
        errorAddJS("divErrorReporte4", "ulListaErrorReporte4", objData)
    }

    return flg;

}

function validaReporteGeneralPA() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var tipo_reporte = $("#TIPOREPORTE").val();

    if (tipo_reporte == 4) {
        if ($("#TIPOREPORTE").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="TIPOREPORTE_listbox"]').parents("span").addClass("valError");
            objData.push({ "TIPOREPORTE": [{ ErrorMessage: "Debe seleccionar el tipo de reporte" }] })
        }
        if ($("#l_T_Mae_Ano_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Ano_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Ano_Id": [{ ErrorMessage: "Debe seleccionar el año" }] })
        }
        if ($("#l_T_Mae_Mes_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Mes_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Mes_Id": [{ ErrorMessage: "Debe seleccionar el mes" }] })
        }

        if (flg) {
            $("#divErrorReporte1").hide();
        }
        else {
            $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
            errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
        }

        return flg;

    }
    else {
        if ($("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == null || $("#l_T_Genm_Persona_Juridica_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Genm_Persona_Juridica_Id_taglist l_T_Genm_Persona_Juridica_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Genm_Persona_Juridica_Id": [{ ErrorMessage: "Debe seleccionar una razón social como mínimo" }] })
        }
        if ($("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Aeronave_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Tipo_Aeronave_Id_taglist l_T_Mae_Tipo_Aeronave_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Tipo_Aeronave_Id": [{ ErrorMessage: "Debe seleccionar una tipo de aeronave como mínimo" }] })
        }
        if ($("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Tipo_Servicio_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Tipo_Servicio_Id_taglist l_T_Mae_Tipo_Servicio_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Tipo_Servicio_Id": [{ ErrorMessage: "Debe seleccionar un tipo de servicio como mínimo" }] })
        }
        if ($("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value() == null || $("#l_T_Mae_Situacion_Aeronave_Id").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Situacion_Aeronave_Id_taglist l_T_Mae_Situacion_Aeronave_Id_listbox"]').parent("div").addClass("valError");
            objData.push({ "l_T_Mae_Situacion_Aeronave_Id": [{ ErrorMessage: "Debe seleccionar la situacion de la Aeronave" }] })
        }
        if ($("#TIPOREPORTE").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="TIPOREPORTE_listbox"]').parents("span").addClass("valError");
            objData.push({ "TIPOREPORTE": [{ ErrorMessage: "Debe seleccionar el tipo de reporte" }] })
        }
        if ($("#l_T_Mae_Ano_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Ano_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Ano_Id": [{ ErrorMessage: "Debe seleccionar el año" }] })
        }
        if ($("#l_T_Mae_Mes_Id").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="l_T_Mae_Mes_Id_listbox"]').parents("span").addClass("valError");
            objData.push({ "l_T_Mae_Mes_Id": [{ ErrorMessage: "Debe seleccionar el mes" }] })
        }

        if (flg) {
            $("#divErrorReporte1").hide();
        }
        else {
            $("#divErrorReporte1").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReporte1"></ul>');
            errorAddJS("divErrorReporte1", "ulListaErrorReporte1", objData)
        }

        return flg;

    }






}