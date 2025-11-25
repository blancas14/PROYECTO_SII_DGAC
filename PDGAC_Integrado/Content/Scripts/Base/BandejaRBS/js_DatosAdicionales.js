$(document).ready(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    
    $("#FECHA_CERT_I").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#FECHA_CONTRATO_GER").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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
        
    $("#FECHA_CONTRATO_SMS").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#FECHA_CONTRATO_QA").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#FECHA_CONTRATO_SI").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#FECHA_CONTRATO_SM").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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
        
    $("#FECHA_ULTIMA_INSP").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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

    $("#FECHA_APLICABLE").css("width", "100%").kendoDatePicker({
        max: new Date(),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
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
    

    $("#ID_TIPO_CLASIFICACION").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_TIPO_TAMANO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOC_GERENTE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOC_SMS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOC_QA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOC_SI").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_DOC_SM").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#l_T_GENM_CERTIFICACION_ISO_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#l_T_GENM_COMPLEJIDAD_PSA_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    
    $("#btnSearchGerente").click(function () {
        _GetInfoRepresentante();
    });

    $('#NUMERO_DOC_GERENTE').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    $("#RefreshGerente").click(function () {
        _RefreshRepresentante();
    });

    //SMS  
    $("#btnSearchSMS").click(function () {
        _GetInfoSMS();
    });

    $('#NUMERO_DOC_SMS').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoSMS();
        }
    });

    $("#RefreshSMS").click(function () {
        _RefreshSMS();
    });

    //QA  
    $("#btnSearchQA").click(function () {
        _GetInfoQA();
    });

    $('#NUMERO_DOC_QA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoQA();
        }
    });

    $("#RefreshQA").click(function () {
        _RefreshQA();
    });

    //SI  
    $("#btnSearchSI").click(function () {
        _GetInfoSI();
    });

    $('#NUMERO_DOC_SI').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoSI();
        }
    });

    $("#RefreshSI").click(function () {
        _RefreshSI();
    });


    //SM
    $("#btnSearchSM").click(function () {
        _GetInfoSM();
    });

    $('#NUMERO_DOC_SM').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoSM();
        }
    });

    $("#RefreshSM").click(function () {
        _RefreshSM();
    });


    $("#btnSaveDatos").click(function () {
        if (validaDatosPSA()) {
            if (validaDatosGerente()) {
                if (validaDatosSMS()) {
                    if (validaDatosQA()) {
                        if (validaDatosSI()) {
                            if (validaDatosSM()) {
                                if (validaOtrosDatos()) {
                                    SaveDatos();
                                }
                            }
                        }
                    }
                }
            }
        }        
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });

});

function SaveDatos() {

    var o_Datos = {
        XID_VIGILANCIA_RBS: $("#XID_VIGILANCIA_RBS").val(),
        XID_DATOS_ADICIONALES_RBS: $("#XID_DATOS_ADICIONALES_RBS").val(),
        FECHA_CERT_I: $("#FECHA_CERT_I").data("kendoDatePicker").value(),
        ID_TIPO_CLASIFICACION: $.trim($("#ID_TIPO_CLASIFICACION").data("kendoComboBox").value()),
        ID_TIPO_TAMANO: $.trim($("#ID_TIPO_TAMANO").data("kendoComboBox").value()),
        XID_CERTIFICACION_ISO: $.trim($("#l_T_GENM_CERTIFICACION_ISO_Idx").data("kendoMultiSelect").value().join()),
        XID_COMPLEJIDAD_PSA: $.trim($("#l_T_GENM_COMPLEJIDAD_PSA_Idx").data("kendoMultiSelect").value().join()),

        XID_TIPO_DOC_GERENTE: $.trim($("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value()),
        NUMERO_DOC_GERENTE: $("#NUMERO_DOC_GERENTE").val(),
        NOMBRE_GERENTE_RES: $("#NOMBRE_GERENTE_RES").val(),
        FECHA_CONTRATO_GER: $("#FECHA_CONTRATO_GER").data("kendoDatePicker").value(),

        XID_TIPO_DOC_SMS: $.trim($("#XID_TIPO_DOC_SMS").data("kendoComboBox").value()),
        NUMERO_DOC_SMS: $("#NUMERO_DOC_SMS").val(),
        NOMBRE_RES_SMS: $("#NOMBRE_RES_SMS").val(),
        FECHA_CONTRATO_SMS: $("#FECHA_CONTRATO_SMS").data("kendoDatePicker").value(),

        XID_TIPO_DOC_QA: $.trim($("#XID_TIPO_DOC_QA").data("kendoComboBox").value()),
        NUMERO_DOC_QA: $("#NUMERO_DOC_QA").val(),
        NOMBRE_RES_QA: $("#NOMBRE_RES_QA").val(),
        FECHA_CONTRATO_QA: $("#FECHA_CONTRATO_QA").data("kendoDatePicker").value(),

        XID_TIPO_DOC_SI: $.trim($("#XID_TIPO_DOC_SI").data("kendoComboBox").value()),
        NUMERO_DOC_SI: $("#NUMERO_DOC_SI").val(),
        NOMBRE_RES_SI: $("#NOMBRE_RES_SI").val(),
        FECHA_CONTRATO_SI: $("#FECHA_CONTRATO_SI").data("kendoDatePicker").value(),

        XID_TIPO_DOC_SM: $.trim($("#XID_TIPO_DOC_SM").data("kendoComboBox").value()),
        NUMERO_DOC_SM: $("#NUMERO_DOC_SM").val(),
        NOMBRE_RES_SM: $("#NOMBRE_RES_SM").val(),
        FECHA_CONTRATO_SM: $("#FECHA_CONTRATO_SM").data("kendoDatePicker").value(),

        FECHA_ULTIMA_INSP: $("#FECHA_ULTIMA_INSP").data("kendoDatePicker").value(),
        FECHA_APLICABLE: $("#FECHA_APLICABLE").data("kendoDatePicker").value(),
        OBSERVACION: $("#OBSERVACION").val()
    };


    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/BandejaRBS/SaveDatosAdicionales",
        contentType: "application/json",
        data: JSON.stringify(o_Datos),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.Rpta) {
                errorAddModelo("divError", "ulListaError", data.Errors);
                desbloqObject();
            } else {
                $("#XID_DATOS_ADICIONALES_RBS").val(data.Id_Datos);
                
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOC_GERENTE").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOC_GERENTE").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosGer", "ulListaErrorDatosGer", data.errores);
                    if (!data.flg_conexion) {
                        $("#NOMBRE_GERENTE_RES").val(''); 
                    }

                }
                else {
                    $('#NOMBRE_GERENTE_RES').val(data.dato.NOMBRE + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").enable(false);
                    $("#NUMERO_DOC_GERENTE").prop('disabled', true);
                    //$('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    //$('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_GERENTE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_GERENTE": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOC_GERENTE").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOC_GERENTE": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosGer").hide();
    }
    else {
        $("#divErrorDatosGer").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosGer"></ul>');
        errorAddJS("divErrorDatosGer", "ulListaErrorDatosGer", objData)
    }

    return flg;
}


function LimpiarRepresentante() {

    $("#NOMBRE_GERENTE_RES").val('');

}


function _RefreshRepresentante() {

    $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").enable(true);
    $("#NUMERO_DOC_GERENTE").prop('disabled', false);
    $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value('');
    $("#NUMERO_DOC_GERENTE").val('');
    $("#NOMBRE_GERENTE_RES").val('');

}



//SMS
function _GetInfoSMS() {
    if (ValidaInfoSMS()) {
        LimpiarSMS();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOC_SMS").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOC_SMS").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosSMS", "ulListaErrorDatosSMS", data.errores);
                    if (!data.flg_conexion) {
                        $("#NOMBRE_RES_SMS").val('');
                    }

                }
                else {
                    $('#NOMBRE_RES_SMS').val(data.dato.NOMBRE + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#XID_TIPO_DOC_SMS").data("kendoComboBox").enable(false);
                    $("#NUMERO_DOC_SMS").prop('disabled', true);
                    //$('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    //$('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoSMS() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SMS").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SMS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SMS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SMS": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOC_SMS").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOC_SMS": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosSMS").hide();
    }
    else {
        $("#divErrorDatosSMS").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSMS"></ul>');
        errorAddJS("divErrorDatosSMS", "ulListaErrorDatosSMS", objData)
    }

    return flg;
}


function LimpiarSMS() {

    $("#NOMBRE_RES_SMS").val('');

}


function _RefreshSMS() {

    $("#XID_TIPO_DOC_SMS").data("kendoComboBox").enable(true);
    $("#NUMERO_DOC_SMS").prop('disabled', false);
    $("#XID_TIPO_DOC_SMS").data("kendoComboBox").value('');
    $("#NUMERO_DOC_SMS").val('');
    $("#NOMBRE_RES_SMS").val('');

}



//QA
function _GetInfoQA() {
    if (ValidaInfoQA()) {
        LimpiarQA();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOC_QA").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOC_QA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosQA", "ulListaErrorDatosQA", data.errores);
                    if (!data.flg_conexion) {
                        $("#NOMBRE_RES_QA").val('');
                    }

                }
                else {
                    $('#NOMBRE_RES_QA').val(data.dato.NOMBRE + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#XID_TIPO_DOC_QA").data("kendoComboBox").enable(false);
                    $("#NUMERO_DOC_QA").prop('disabled', true);
                    //$('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    //$('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoQA() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_QA").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_QA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_QA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_QA": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOC_QA").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOC_QA": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosQA").hide();
    }
    else {
        $("#divErrorDatosQA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosQA"></ul>');
        errorAddJS("divErrorDatosQA", "ulListaErrorDatosQA", objData)
    }

    return flg;
}


function LimpiarQA() {

    $("#NOMBRE_RES_QA").val('');

}


function _RefreshQA() {

    $("#XID_TIPO_DOC_QA").data("kendoComboBox").enable(true);
    $("#NUMERO_DOC_QA").prop('disabled', false);
    $("#XID_TIPO_DOC_QA").data("kendoComboBox").value('');
    $("#NUMERO_DOC_QA").val('');
    $("#NOMBRE_RES_QA").val('');

}

//SI
function _GetInfoSI() {
    if (ValidaInfoSI()) {
        LimpiarSI();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOC_SI").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOC_SI").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosSI", "ulListaErrorDatosSI", data.errores);
                    if (!data.flg_conexion) {
                        $("#NOMBRE_RES_SI").val('');
                    }

                }
                else {
                    $('#NOMBRE_RES_SI').val(data.dato.NOMBRE + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#XID_TIPO_DOC_SI").data("kendoComboBox").enable(false);
                    $("#NUMERO_DOC_SI").prop('disabled', true);
                    //$('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    //$('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoSI() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SI").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SI": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOC_SI").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOC_SI": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosSI").hide();
    }
    else {
        $("#divErrorDatosSI").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSI"></ul>');
        errorAddJS("divErrorDatosSI", "ulListaErrorDatosSI", objData)
    }

    return flg;
}


function LimpiarSI() {

    $("#NOMBRE_RES_SI").val('');

}


function _RefreshSI() {

    $("#XID_TIPO_DOC_SI").data("kendoComboBox").enable(true);
    $("#NUMERO_DOC_SI").prop('disabled', false);
    $("#XID_TIPO_DOC_SI").data("kendoComboBox").value('');
    $("#NUMERO_DOC_SI").val('');
    $("#NOMBRE_RES_SI").val('');

}


//SM
function _GetInfoSM() {
    if (ValidaInfoSM()) {
        LimpiarSM();
        $.ajax({
            dataType: "json",
            url: "/InspeccionListaDSA/GetDatosRepresentante",
            data: {
                XID_TIPO_DOCUMENTO: $("#XID_TIPO_DOC_SM").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DOC_SM").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosSM", "ulListaErrorDatosSM", data.errores);
                    if (!data.flg_conexion) {
                        $("#NOMBRE_RES_SM").val('');
                    }

                }
                else {
                    $('#NOMBRE_RES_SM').val(data.dato.NOMBRE + ' ' + data.dato.APELLIDO_PATERNO + ' ' + data.dato.APELLIDO_MATERNO);
                    $("#XID_TIPO_DOC_SM").data("kendoComboBox").enable(false);
                    $("#NUMERO_DOC_SM").prop('disabled', true);
                    //$('#APELLIDO_PATERNO_RESP').val(data.dato.APELLIDO_PATERNO);
                    //$('#APELLIDO_MATERNO_RESP').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoSM() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SM").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SM").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SM_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SM": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DOC_SM").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DOC_SM": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosSM").hide();
    }
    else {
        $("#divErrorDatosSM").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSM"></ul>');
        errorAddJS("divErrorDatosSM", "ulListaErrorDatosSM", objData)
    }

    return flg;
}


function LimpiarSM() {

    $("#NOMBRE_RES_SM").val('');

}


function _RefreshSM() {

    $("#XID_TIPO_DOC_SM").data("kendoComboBox").enable(true);
    $("#NUMERO_DOC_SM").prop('disabled', false);
    $("#XID_TIPO_DOC_SM").data("kendoComboBox").value('');
    $("#NUMERO_DOC_SM").val('');
    $("#NOMBRE_RES_SM").val('');

}



function validaDatosPSA() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_CERT_I").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CERT_I").parents("span").addClass("valError");
        objData.push({ "FECHA_CERT_I": [{ ErrorMessage: "Debe ingresar una fecha de certificación inicial" }] });
        $("#FECHA_CERT_I").focus();
    }
    if ($("#ID_TIPO_CLASIFICACION").data("kendoComboBox").value() == null || $("#ID_TIPO_CLASIFICACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_CLASIFICACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_CLASIFICACION": [{ ErrorMessage: "Debe seleccionar el tipo de clasificación" }] });
        $("#ID_TIPO_CLASIFICACION").data("kendoComboBox").input.focus();
    }
    if ($("#ID_TIPO_TAMANO").data("kendoComboBox").value() == null || $("#ID_TIPO_TAMANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_TAMANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_TAMANO": [{ ErrorMessage: "Debe seleccionar el tipo de tamaño" }] });
        $("#ID_TIPO_TAMANO").data("kendoComboBox").input.focus();
    }
    if ($("#l_T_GENM_CERTIFICACION_ISO_Idx").data("kendoMultiSelect").value() == null || $("#l_T_GENM_CERTIFICACION_ISO_Idx").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_GENM_CERTIFICACION_ISO_Idx_taglist l_T_GENM_CERTIFICACION_ISO_Idx_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_GENM_CERTIFICACION_ISO_Idx": [{ ErrorMessage: "Debe seleccionar una certificación ISO como mínimo" }] });
        $("#l_T_GENM_CERTIFICACION_ISO_Idx").data("kendoMultiSelect").input.focus();
    }
    if ($("#l_T_GENM_COMPLEJIDAD_PSA_Idx").data("kendoMultiSelect").value() == null || $("#l_T_GENM_COMPLEJIDAD_PSA_Idx").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_GENM_COMPLEJIDAD_PSA_Idx_taglist l_T_GENM_COMPLEJIDAD_PSA_Idx_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_GENM_COMPLEJIDAD_PSA_Idx": [{ ErrorMessage: "Debe seleccionar una complejidad como mínimo" }] });
        $("#l_T_GENM_COMPLEJIDAD_PSA_Idx").data("kendoMultiSelect").input.focus();
    }

    if (flg) {
        $("#divErrorDatosPSA").hide();
    }
    else {
        $("#divErrorDatosPSA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosPSA"></ul>');
        errorAddJS("divErrorDatosPSA", "ulListaErrorDatosPSA", objData)
    }

    return flg;
}


function validaDatosGerente() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_GERENTE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_GERENTE": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] });
        $("#XID_TIPO_DOC_GERENTE").data("kendoComboBox").input.focus();
    }
    if ($("#NUMERO_DOC_GERENTE").val() == "") {
        flg = false;
        $("#NUMERO_DOC_GERENTE").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOC_GERENTE": [{ ErrorMessage: "Debe ingresar el número de documento" }] });
        $("#NUMERO_DOC_GERENTE").focus();
    }
    if ($("#NOMBRE_GERENTE_RES").val() == "") {
        flg = false;
        $("#NOMBRE_GERENTE_RES").parents("span").addClass("valError");
        objData.push({ "NOMBRE_GERENTE_RES": [{ ErrorMessage: "Debe ingresar el nombre completo" }] });
        $("#NOMBRE_GERENTE_RES").focus();
}
    if ($("#FECHA_CONTRATO_GER").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CONTRATO_GER").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_GER": [{ ErrorMessage: "Debe ingresar una fecha de contratación" }] });
        $("#FECHA_CONTRATO_GER").focus();
    }

    if (flg) {
        $("#divErrorDatosGer").hide();
    }
    else {
        $("#divErrorDatosGer").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosGer"></ul>');
        errorAddJS("divErrorDatosGer", "ulListaErrorDatosGer", objData)
    }

    return flg;
}


function validaDatosSMS() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SMS").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SMS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SMS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SMS": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] });
        $("#XID_TIPO_DOC_SMS").data("kendoComboBox").input.focus();
    }
    if ($("#NUMERO_DOC_SMS").val() == "") {
        flg = false;
        $("#NUMERO_DOC_SMS").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOC_SMS": [{ ErrorMessage: "Debe ingresar el número de documento" }] });
        $("#NUMERO_DOC_SMS").focus();
    }
    if ($("#NOMBRE_RES_SMS").val() == "") {
        flg = false;
        $("#NOMBRE_RES_SMS").parents("span").addClass("valError");
        objData.push({ "NOMBRE_RES_SMS": [{ ErrorMessage: "Debe ingresar el nombre completo" }] });
        $("#NOMBRE_RES_SMS").focus();
    }
    if ($("#FECHA_CONTRATO_SMS").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CONTRATO_SMS").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_SMS": [{ ErrorMessage: "Debe ingresar una fecha de contratación" }] });
        $("#FECHA_CONTRATO_SMS").focus();
    }

    if (flg) {
        $("#divErrorDatosSMS").hide();
    }
    else {
        $("#divErrorDatosSMS").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSMS"></ul>');
        errorAddJS("divErrorDatosSMS", "ulListaErrorDatosGer", objData)
    }

    return flg;
}

function validaDatosQA() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_QA").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_QA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_QA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_QA": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] });
        $("#XID_TIPO_DOC_QA").data("kendoComboBox").input.focus();
    }
    if ($("#NUMERO_DOC_QA").val() == "") {
        flg = false;
        $("#NUMERO_DOC_QA").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOC_QA": [{ ErrorMessage: "Debe ingresar el número de documento" }] });
        $("#NUMERO_DOC_QA").focus();
    }
    if ($("#NOMBRE_RES_QA").val() == "") {
        flg = false;
        $("#NOMBRE_RES_QA").parents("span").addClass("valError");
        objData.push({ "NOMBRE_RES_QA": [{ ErrorMessage: "Debe ingresar el nombre completo" }] });
        $("#NOMBRE_RES_QA").focus();
    }
    if ($("#FECHA_CONTRATO_QA").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CONTRATO_QA").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_QA": [{ ErrorMessage: "Debe ingresar una fecha de contratación" }] })
        $("#FECHA_CONTRATO_QA").focus();
        $("#FECHA_CONTRATO_QA").focus();
    }

    if (flg) {
        $("#divErrorDatosQA").hide();
    }
    else {
        $("#divErrorDatosQA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosQA"></ul>');
        errorAddJS("divErrorDatosQA", "ulListaErrorDatosQA", objData)
    }

    return flg;
}

function validaDatosSI() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SI").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SI").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SI_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SI": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] });
        $("#XID_TIPO_DOC_SI").data("kendoComboBox").input.focus();
    }
    if ($("#NUMERO_DOC_SI").val() == "") {
        flg = false;
        $("#NUMERO_DOC_SI").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOC_SI": [{ ErrorMessage: "Debe ingresar el número de documento" }] });
        $("#NUMERO_DOC_SI").focus();
    }
    if ($("#NOMBRE_RES_SI").val() == "") {
        flg = false;
        $("#NOMBRE_RES_SI").parents("span").addClass("valError");
        objData.push({ "NOMBRE_RES_SI": [{ ErrorMessage: "Debe ingresar el nombre completo" }] });
        $("#NOMBRE_RES_SI").focus();
    }
    if ($("#FECHA_CONTRATO_SI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CONTRATO_SI").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_SI": [{ ErrorMessage: "Debe ingresar una fecha de contratación" }] })
        $("#FECHA_CONTRATO_SI").focus();
    }

    if (flg) {
        $("#divErrorDatosSI").hide();
    }
    else {
        $("#divErrorDatosSI").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSI"></ul>');
        errorAddJS("divErrorDatosSI", "ulListaErrorDatosSI", objData)
    }

    return flg;
}

function validaDatosSM() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_DOC_SM").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_SM").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_SM_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_SM": [{ ErrorMessage: "Debe seleccionar el tipo de documento" }] });
        $("#XID_TIPO_DOC_SM").data("kendoComboBox").input.focus();
    }
    if ($("#NUMERO_DOC_SM").val() == "") {
        flg = false;
        $("#NUMERO_DOC_SM").parents("span").addClass("valError");
        objData.push({ "NUMERO_DOC_SM": [{ ErrorMessage: "Debe ingresar el número de documento" }] });
        $("#NUMERO_DOC_SM").focus();
    }
    if ($("#NOMBRE_RES_SM").val() == "") {
        flg = false;
        $("#NOMBRE_RES_SM").parents("span").addClass("valError");
        objData.push({ "NOMBRE_RES_SM": [{ ErrorMessage: "Debe ingresar el nombre completo" }] });
        $("#NOMBRE_RES_SM").focus();
    }
    if ($("#FECHA_CONTRATO_SM").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_CONTRATO_SM").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_SM": [{ ErrorMessage: "Debe ingresar una fecha de contratación" }] });
        $("#FECHA_CONTRATO_SM").focus();
    }

    if (flg) {
        $("#divErrorDatosSM").hide();
    }
    else {
        $("#divErrorDatosSM").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosSM"></ul>');
        errorAddJS("divErrorDatosSM", "ulListaErrorDatosSM", objData)
    }

    return flg;
}

function validaOtrosDatos() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    

    if ($("#FECHA_ULTIMA_INSP").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_ULTIMA_INSP").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_SM": [{ ErrorMessage: "Debe ingresar la fecha de la ultima inspección" }] });
        $("#FECHA_ULTIMA_INSP").focus();
    }

    if ($("#FECHA_APLICABLE").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_APLICABLE").parents("span").addClass("valError");
        objData.push({ "FECHA_CONTRATO_SM": [{ ErrorMessage: "Debe ingresar una fecha de vencimiento aplicable" }] });
        $("#FECHA_APLICABLE").focus();
    }
    if ($("#OBSERVACION").val() == "") {
        flg = false;
        $("#OBSERVACION").parents("span").addClass("valError");
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] });
        $("#OBSERVACION").focus();
    }


    if (flg) {
        $("#divErrorDatosOtros").hide();
    }
    else {
        $("#divErrorDatosOtros").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosOtros"></ul>');
        errorAddJS("divErrorDatosOtros", "ulListaErrorDatosOtros", objData)
    }

    return flg;
}