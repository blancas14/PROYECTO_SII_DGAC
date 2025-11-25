var dataEmpresas;
$(document).ready(function () {
    var aaaa = $("#XID_ANIO").val();
    var FLG_RESULT = $("#FLG_RESULT").val().trim();
    if (FLG_RESULT == "N") {
        console.log('ss');
        dataEmpresas = ajaxEmpresas();
    }

    //$("#FECHA_INICIO").css("width", "100%").kendoDatePicker();
    //$("#FECHA_FIN").css("width", "100%").kendoDatePicker();
    $("#FECHA_ASIGNACION").css("width", "100%").kendoDatePicker();

    console.log(aaaa);
    $("#FECHA_INICIO").css("width", "100%").kendoDatePicker({
        //min: new Date(aaaa, parseInt(mm) - 1, 1),
        min: new Date(aaaa, 0,1),
        max: new Date(aaaa, 11, 31),
        //max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia)),
        //max: new Date(today),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }

        }
    });

    $("#FECHA_FIN").css("width", "100%").kendoDatePicker({
        //min: new Date(aaaa, parseInt(mm) - 1, 1),
        min: new Date(aaaa, 0, 1),
        max: new Date(aaaa, 11, 31),
        //max: new Date(aaaa, parseInt(mm) - 1, parseInt(dia)),
        //max: new Date(today),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }

        }
    });

    if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null || $("#FECHA_INICIO").val() == "01/01/1900") {
        $("#FECHA_INICIO").data("kendoDatePicker").value("");
        $("#FECHA_INICIO").val('');
    }
    if ($("#FECHA_FIN").data("kendoDatePicker").value() == null || $("#FECHA_FIN").val() == "01/01/1900") {
        $("#FECHA_FIN").data("kendoDatePicker").value("");
        $("#FECHA_FIN").val('');
    }
    if ($("#FECHA_ASIGNACION").data("kendoDatePicker").value() == null || $("#FECHA_ASIGNACION").val() == "01/01/1900") {
        $("#FECHA_ASIGNACION").data("kendoDatePicker").value("");
        $("#FECHA_ASIGNACION").val('');
    }

    //$("#FECHA_INICIO").data("kendoDatePicker").enable(false);
    //$("#FECHA_FIN").data("kendoDatePicker").enable(false);

    $("#XID_TIPO_INSPECTOR").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_CORTA",
        dataValueField: "XID_TIPO_INSPECTOR",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XPERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONA_JURIDICA",
        filter: "contains",
        open: function () {
            $("#XPERSONA_JURIDICA").data("kendoComboBox").value("");
            $("#XPERSONA_JURIDICA").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XPERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XPERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/TipoInspectorEmpCoordDS/ListarGiroHabilitacionAirOpe',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            ID_COORDINACION_TECNICA: $("#txtCoordTec").val(),
                            XPERSONA_JURIDICA: $.trim($("#XPERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {
                                var T_GENM_GIRO = data.T_GENM_GIRO;

                                var lGiroHab = [];
                                $.each(T_GENM_GIRO, function (index, value) {
                                    var oGiroHab = {
                                        value: value.XGIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lGiroHab.push(oGiroHab);
                                });


                                var multiselect = $("#XIDGIRO").data("kendoMultiSelect");
                                console.log(lGiroHab);
                                multiselect.setDataSource(lGiroHab);
                                multiselect.value([]);
                            }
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

    $("#XIDGIRO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });


    $("#btnRegistrarEmpresaGiroAirOpe").bind("click", function () {

        var RESULT = $("#FLG_RESULT").val().trim();

        if (RESULT == "N") {
            if (validDatosTipoAeroModeloPa()) {
                if (validFecha()) {
                    var T_GENM_TIPO_INSPECTOR_EMP_DS = {
                        ID_TIPO_INSPECTOR_EMP: 0,
                        XPERSONA_JURIDICA: $("#XPERSONA_JURIDICA").val().trim(),
                        FECHA_INICIO: $("#FECHA_INICIO").val(),
                        FECHA_FIN: $("#FECHA_FIN").val(),
                        FECHA_ASIGNACION: $("#FECHA_ASIGNACION").val(),
                        ID_USUARIO_REG: null,
                        FEC_REG: null,
                        ID_USUARIO_ACT: null,
                        FEC_ACT: null,
                        XTIPO_INSPECTOR_DS: $("#txtIdInspectorEmpsDS").val().trim(),
                        XINSPECTOR: $("#txtInspectorDS").val().trim(),
                        FLG_RESPONSABLE: $('#FLG_RESPONSABLE').is(':checked') == true ? true : false,
                        XTIPO_INSPECTOR_EMP_DS: $('#XTIPO_INSPECTOR_EMP_DS').val(),
                        XID_TIPO_INSPECTOR: $('#XID_TIPO_INSPECTOR').val()

                    }
                    console.log(T_GENM_TIPO_INSPECTOR_EMP_DS);
                    //console.Log(T_GENM_TIPO_INSPECTOR_EMP_DS);

                    var lTipoGiroHabi = $("#XIDGIRO").data('kendoMultiSelect');
                    var objDataTipoGiroHabi = [];
                    $.each(lTipoGiroHabi.value(), function (index, value) {
                        var oTipoGiroHabi = {
                            XID_GIRO: value
                        }
                        objDataTipoGiroHabi.push(oTipoGiroHabi);
                    });

                    console.log(T_GENM_TIPO_INSPECTOR_EMP_DS);
                    console.log(objDataTipoGiroHabi);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/TipoInspectorEmpCoordDS/SaveTipoInspEmpDSAirOpe',
                        type: 'POST',
                        data: JSON.stringify({ o_T_GENM_TIPO_INSPECTOR_EMP_DS: T_GENM_TIPO_INSPECTOR_EMP_DS, objDataTipoGiroHabi: objDataTipoGiroHabi }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                $("#contenedor2").modal('hide');
                                //cargarTipoResultadoExamen();
                                $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                                $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                            }

                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });
                }
                
            }
        }
        else {
            if (validDatosTipoAeroModeloPa()) {
                if (validFecha()) {
                    var T_GENM_TIPO_INSPECTOR_EMP_DS = {
                        ID_TIPO_INSPECTOR_EMP: 0,
                        FECHA_INICIO: $("#FECHA_INICIO").val(),
                        FECHA_FIN: $("#FECHA_FIN").val(),
                        FECHA_ASIGNACION: $("#FECHA_ASIGNACION").val(),
                        ID_USUARIO_REG: null,
                        FEC_REG: null,
                        ID_USUARIO_ACT: null,
                        FEC_ACT: null,
                        FLG_RESPONSABLE: $('#FLG_RESPONSABLE').is(':checked') == true ? true : false,
                        XTIPO_INSPECTOR_EMP_DS: $('#XTIPO_INSPECTOR_EMP_DS').val(),
                        XID_TIPO_INSPECTOR: $('#XID_TIPO_INSPECTOR').val(),
                        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
                    }

                        console.log(T_GENM_TIPO_INSPECTOR_EMP_DS);
                    
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/TipoInspectorEmpCoordDS/SaveTipoInspEmpDSAirOpe',
                        type: 'POST',
                        data: JSON.stringify({ o_T_GENM_TIPO_INSPECTOR_EMP_DS: T_GENM_TIPO_INSPECTOR_EMP_DS }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
                            } else {

                                $("#contenedor2").modal('hide');
                                //cargarTipoResultadoExamen();
                                $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').dataSource.read();
                                $('#gridTipoInspecEmpCoordDSAirOpe').data('kendoGrid').refresh();

                            }

                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });
                }                
            }
        }
    });

});



function ajaxEmpresas() {
    $.ajax({
        datatype: 'json',
        url: '/TipoInspectorEmpCoordDS/ListarEmpresaCoordDS',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XTIPOINSPECTOR: $('#txtIdInspectorEmpsDS').val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var lObjeto = [];
            if (!data.rpta) {
                errorAddModelo("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", data.errores);
            } else {
                var T_GENM_PERSONA_JURIDICA = data.data;

                lObjeto.push({
                    XPERSONA_JURIDICA: 0,
                    RAZON_SOCIAL: "[SELECCIONE]"
                });
                $.each(T_GENM_PERSONA_JURIDICA, function (index, value) {
                    var Objeto = {
                        XPERSONA_JURIDICA: value.XPERSONAJURIDICA,
                        RAZON_SOCIAL: value.RAZON_SOCIAL
                    }
                    lObjeto.push(Objeto);
                });
                console.log(lObjeto);
                var select = $("#XPERSONA_JURIDICA").data("kendoComboBox");
                select.setDataSource(lObjeto);
                select.value([]);
                //gridTipoInspecEmpCoordDS("", lObjeto);
                //EditGrillaTipoInsEmpDS(lObjeto);
            }
            desbloqObject();
            return lObjeto;
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}

function validDatosTipoAeroModeloPa() {

    var RESULT = $("#FLG_RESULT").val().trim();


    if (RESULT == "N") {

        $(".valError").removeClass("valError");
        var objData = [];
        var flg = true;

        if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_INICIO").parents("span").addClass("valError");
            objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una fecha válida para la fecha inicio" }] })
        }
        if ($("#FECHA_FIN").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_FIN").parents("span").addClass("valError");
            objData.push({ "FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha válida para la fecha fin" }] })
        }
        if ($("#FECHA_ASIGNACION").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_ASIGNACION").parents("span").addClass("valError");
            objData.push({ "FECHA_ASIGNACION": [{ ErrorMessage: "Debe ingresar una fecha válida para la fecha asignación" }] })
        }
        if ($("#XPERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XPERSONA_JURIDICA").data("kendoComboBox").value() == "" || $("#XPERSONA_JURIDICA").data("kendoComboBox").value() == "0") {
            flg = false;
            $('[aria-owns="XPERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
            objData.push({ "XPERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la razón social" }] })
        }
        if ($("#XIDGIRO").data("kendoMultiSelect").value() == null || $("#XIDGIRO").data("kendoMultiSelect").value() == "") {
            flg = false;
            $('[aria-owns="XIDGIRO_taglist XIDGIRO_listbox"]').parent("div").addClass("valError");
            objData.push({ "XIDGIRO": [{ ErrorMessage: "Debe seleccionar el giro" }] })
        }

        if ($("#XID_TIPO_INSPECTOR").data("kendoComboBox").value() == null || $("#XID_TIPO_INSPECTOR").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_INSPECTOR_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el tipo inspector" }] })
        }

        if (flg) {
            $("#divErrorEmpresaGiroAirOpe").hide();
        }
        else {
            $("#divErrorEmpresaGiroAirOpe").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmpresaGiroAirOpe"></ul>');
            errorAddJS("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", objData)
        }

        return flg;


    }
    else {

        $(".valError").removeClass("valError");
        var objData = [];
        var flg = true;

        if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_INICIO").parents("span").addClass("valError");
            objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha inicio" }] })
        }
        if ($("#FECHA_FIN").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_FIN").parents("span").addClass("valError");
            objData.push({ "FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha fin" }] })
        }
        if ($("#FECHA_ASIGNACION").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#FECHA_ASIGNACION").parents("span").addClass("valError");
            objData.push({ "FECHA_ASIGNACION": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha asignación" }] })
        }

        if ($("#XID_TIPO_INSPECTOR").data("kendoComboBox").value() == null || $("#XID_TIPO_INSPECTOR").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_INSPECTOR_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el tipo inspector" }] })
        }

        if (flg) {
            $("#divErrorEmpresaGiroAirOpe").hide();
        }
        else {
            $("#divErrorEmpresaGiroAirOpe").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmpresaGiroAirOpe"></ul>');
            errorAddJS("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", objData)
        }

        return flg;
    }

}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    
    if ($("#FECHA_ASIGNACION").data("kendoDatePicker").value() > $("#FECHA_FIN").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_ASIGNACION").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN": [{ ErrorMessage: "La Fecha Asignación no puede ser mayor que la Fecha Fin" }] })
    }

    if (flg) {
        $("#divErrorEmpresaGiroAirOpe").hide();
    }
    else {
        $("#divErrorEmpresaGiroAirOpe").html('<strong>No se puede grabar</strong><ul id="ulListaErrorEmpresaGiroAirOpe"></ul>');
        errorAddJS("divErrorEmpresaGiroAirOpe", "ulListaErrorEmpresaGiroAirOpe", objData)
    }
    
    return flg;
}