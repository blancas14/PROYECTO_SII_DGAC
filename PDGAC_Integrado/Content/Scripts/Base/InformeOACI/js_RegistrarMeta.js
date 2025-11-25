$(document).ready(function () {
    $("#FECHA_META_INICIO").css("width", "100%").kendoDatePicker();
    $("#FECHA_META_FINAL").css("width", "100%").kendoDatePicker();
    
    var start = $("#FECHA_PROGRAMA_INICIO").css("width", "100%").kendoDatePicker({
        
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(),
                dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            } else if (value > dt.max()) {
                dt.value(dt.max())
            }
            var d = new Date(start.value());
            end.value("");
            end.min(d);
            end.max(new Date(d.getFullYear(), d.getMonth() + 1, 0));

            /*
            cumple.value("");
            cumple.min(d);
            cumple.max(new Date(aaaa, mm, 0));*/
        }
    }).data("kendoDatePicker");

    var end = $("#FECHA_PROGRAMA_FINAL").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }
            //cumple.value("");
            //$("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").value(1);
        }
    }).data("kendoDatePicker");

    //$("#FECHA_PROGRAMA_FINAL").css("width", "100%").kendoDatePicker();

    $("#btnBack").bind("click", function () {
        url = "/InformeOACI/Bandeja";
        window.location = url;
    });

    $('.slectOnex').on('change', function () {
        $('.slectOne').not(this).prop('checked', false);
        //$('#result').html($(this).data("id"));
        if ($(this).is(":checked")){
            
            $("#XID_PERSONA_NATURAL").val($(this).data("id"));
            $("#divNombre p").html($(this).data("nombre"));
            $("#divApPaterno p").html($(this).data("paterno"));
            $("#divApMaterno p").html($(this).data("materno"));
            $("#XID_DIRECCION_MTC_RRHH").val($(this).data("iddireccion"));
            $("#XID_COORDINACION_TECNICA_RRHH").val($(this).data("idcoordinacion"));
            $("#divDireccion p").html($(this).data("direccion"));
            $("#divCT p").html($(this).data("coodinacion"));
            $("#imgAccount").removeAttr("src");
            $("#imgAccount").attr("src", "data:image/png;base64," + $(this).data("foto"));
            
            $("#divDatosPersonal").show();
            $("#divDatosMeta").show();
            $(".valError").removeClass("valError");
            $("#divError").hide();
            $("#NOMBRE_COMPLETO").val($(this).data("fullname"));
            $("#NOMBRE_COMPLETO").toggleDisable();
        }   
        else {
            LimpiarPersonal();
        }
            
    });

    $("#btnSaveMeta").click(function () {
        if (validaMeta()) {
            if (validFechas()) {
                if (validaActividad()) {
                    if (validFechaAct()) {
                        if (validFechaIntervalo()) {
                            if (validPersona()) {
                                SaveMeta();
                            }
                        }                        
                    }
                }
            }
        }
    });

    $("#btnRefreshPersonal").click(function () {
        LimpiarPersonal();
    });

});

function LimpiarPersonal() {
    $("#XID_PERSONA_NATURAL").val('');
    $("#divNombre p").html('');
    $("#divApPaterno p").html('');
    $("#divApMaterno p").html('');
    $("#XID_DIRECCION_MTC_RRHH").val('');
    $("#XID_COORDINACION_TECNICA_RRHH").val('');
    $("#divDireccion p").html('');
    $("#divCT p").html('');
    $("#imgAccount").removeAttr("src");
    
    $("#divDatosPersonal").hide();
    $("#divDatosMeta").hide();
    $(".valError").removeClass("valError");
    $("#divError").hide();
    $("#NOMBRE_COMPLETO").val('');
    $("#NOMBRE_COMPLETO").toggleEnable();
}

function validPersonax() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PERSONA_NATURAL").val() == "") {
        flg = false;
        $("#NOMBRE_COMPLETO").parents("span").addClass("valError");
        objData.push({ "NOMBRE_COMPLETO": [{ ErrorMessage: "Debe seleccionar un nombre valido" }] })
        $("#NOMBRE_COMPLETO").focus();
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validaMeta() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#META").val() == "") {
        flg = false;
        $("#META").parents("span").addClass("valError");
        objData.push({ "META": [{ ErrorMessage: "Debe ingresar la meta" }] })
        $("#META").focus();
    }

    if ($("#FECHA_META_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_META_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_META_INICIO": [{ ErrorMessage: "Debe ingresar la fecha meta inicio" }] })
        $("#FECHA_META_INICIO").focus();
    }

    if ($("#FECHA_META_FINAL").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_META_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_META_FINAL": [{ ErrorMessage: "Debe ingresar la fecha meta fin" }] })
        $("#FECHA_META_FINAL").focus();
    }

    if (flg) {
        $("#divErrorMeta").hide();
    }
    else {
        $("#divErrorMeta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMeta"></ul>');
        errorAddJS("divErrorMeta", "ulListaErrorMeta", objData)
    }

    return flg;
}


function validFechas() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_META_INICIO").data("kendoDatePicker").value() > $("#FECHA_META_FINAL").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_META_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_META_FINAL": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divErrorMeta").hide();
    }
    else {
        $("#divErrorMeta").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMeta"></ul>');
        errorAddJS("divErrorMeta", "ulListaErrorMeta", objData)
    }

    return flg;
}

function validaActividad() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#ACTIVIDAD").val() == "") {
        flg = false;
        $("#ACTIVIDAD").parents("span").addClass("valError");
        objData.push({ "ACTIVIDAD": [{ ErrorMessage: "Debe ingresar la actividad" }] })
        $("#ACTIVIDAD").focus();
    }
    if ($("#ENTREGABLE").val() == "") {
        flg = false;
        $("#ENTREGABLE").parents("span").addClass("valError");
        objData.push({ "ENTREGABLE": [{ ErrorMessage: "Debe ingresar el entregable" }] })
        $("#ENTREGABLE").focus();
    }
    if ($("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PROGRAMA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_INICIO": [{ ErrorMessage: "Debe ingresar la fecha programada inicio" }] })
        $("#FECHA_PROGRAMA_INICIO").focus();
    }
    if ($("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_PROGRAMA_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_FINAL": [{ ErrorMessage: "Debe ingresar la fecha programada fin" }] })
        $("#FECHA_PROGRAMA_FINAL").focus();
    }

    if (flg) {
        $("#divErrorActividad").hide();
    }
    else {
        $("#divErrorActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorActividad"></ul>');
        errorAddJS("divErrorActividad", "ulListaErrorActividad", objData)
    }

    return flg;
}

function validFechaAct() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value() > $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_PROGRAMA_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_FINAL": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divErrorActividad").hide();
    }
    else {
        $("#divErrorActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorActividad"></ul>');
        errorAddJS("divErrorActividad", "ulListaErrorActividad", objData)
    }

    return flg;
}

function validFechaIntervalo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value() > $("#FECHA_META_FINAL").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_PROGRAMA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_INICIO": [{ ErrorMessage: "La Fecha programada inicio debe estar en el rango de fechas de la meta" }] })
        $("#FECHA_PROGRAMA_INICIO").focus();
    }
    if ($("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value() < $("#FECHA_META_INICIO").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_PROGRAMA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_PROGRAMA_INICIO": [{ ErrorMessage: "La Fecha programada inicio debe estar en el rango de fechas de la meta" }] })
        $("#FECHA_PROGRAMA_INICIO").focus();
    }

    if (flg) {
        $("#divErrorActividad").hide();
    }
    else {
        $("#divErrorActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorActividad"></ul>');
        errorAddJS("divErrorActividad", "ulListaErrorActividad", objData)
    }

    return flg;
}

function validPersona() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var list = [];
    $('input[name*="chkInspPersona"]').each(function () {
        if ($(this).is(':checked')) {
            list.push($(this).val());
        }
    });

    if (list.length == 0) {
        flg = false;
        objData.push({ "chkInspPersona": [{ ErrorMessage: "Debe Seleccionar al menos  una persona" }] })
    }



    if (flg) {
        $("#divErrorPersona").hide();
    }
    else {
        $("#divErrorPersona").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPersona"></ul>');
        errorAddJS("divErrorPersona", "ulListaErrorPersona", objData)
    }

    return flg;
}

function SaveMeta() {

    var T_GENM_META_OACI = {
        XID_META_OACI: $("#XID_META_OACI").val(),
        XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
        XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
        META: $("#META").val(),
        FECHA_META_INICIO: $("#FECHA_META_INICIO").data("kendoDatePicker").value(),
        FECHA_META_FINAL: $("#FECHA_META_FINAL").data("kendoDatePicker").value(),
        FLG_COORDINADOR: 1,
        FLG_DIRECTOR: 0
    };
    console.log(T_GENM_META_OACI);


    var T_GEND_ACTIVIDAD_OACI = {
        XID_ACTIVIDAD_OACI: $("#XID_ACTIVIDAD_OACI").val(),
        META: $("#META").val(),
        ACTIVIDAD: $("#ACTIVIDAD").val(),
        ENTREGABLE: $("#ENTREGABLE").val(),
        FECHA_PROGRAMA_INICIO: $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value(),
        FECHA_PROGRAMA_FINAL: $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value()
    };
    console.log(T_GEND_ACTIVIDAD_OACI);

    var l_trabajador = [];
    $('input[name*="chkInspPersona"]').each(function () {
        if ($(this).is(':checked')) {

            var idx = $(this).val();
            var array_inspeccion = idx.split('|');

            var T_GENM_TRABAJADOR = {
                XID_PERSONA_NATURAL: array_inspeccion[0],
                XID_DIRECCION_COORDINACION: array_inspeccion[1],
                XID_COORDINACION_TECNICA: array_inspeccion[2]
            }

            l_trabajador.push(T_GENM_TRABAJADOR);
        }
    });

    console.log(l_trabajador);

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InformeOACI/SaveAsignaMeta',
        type: 'POST',
        data: JSON.stringify({ objMeta: T_GENM_META_OACI, objActividad: T_GEND_ACTIVIDAD_OACI, l_Trabajador: l_trabajador }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divError", "ulListaError", data.errores);
                
            } else {
                
                bootbox.alert({
                    message: "<b>Se guardo los datos correctamente</b>",
                    callback: function () {
                        window.location = "/InformeOACI/RegistrarMeta";
                    }
                })

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}