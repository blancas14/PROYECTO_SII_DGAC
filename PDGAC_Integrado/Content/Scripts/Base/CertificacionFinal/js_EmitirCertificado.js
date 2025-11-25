$(document).ready(function () {

    var giro = document.getElementById("giroValue").value;
    var subgiro = document.getElementById("subgiroValue").value;

    if ($("#DESC_SUBGIRO").val() == "")
        $("#Subclasificacion").hide();
    else
        $("#Subclasificacion").show();

    if (giro == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || giro == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO" || giro == "SERVICIO ESPECIALIZADO AEROPORTUARIOS" || (giro == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && subgiro == "CENTRO DE INSTRUCCION")) {
        $("#div-archivo-1").show();
        $("#div-archivo-2").show();
        $("#div-archivo-3").show();
    }
    else if ((giro == "EXPLOTADOR DE SERVICIOS AÉREOS" && subgiro == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || (giro == "AVIACIÓN GENERAL" && subgiro == "AVIACION GENERAL") || giro == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO" || giro == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL" || giro == "AGENTES ACREDITADOS") {
        $("#div-archivo-1").show();
        $("#div-archivo-2").show();
        $("#div-archivo-3").hide();
    } else {
        $("#div-archivo-1").show();
        $("#div-archivo-2").hide();
        $("#div-archivo-3").hide();
    }

    if (giro == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || giro == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Permiso de Operación:');
        $("#txtArchivo3").text('Lista de Capacidades:');
    }
    else if (giro == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && subgiro == "CENTRO DE INSTRUCCION") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Autorización de Funcionamiento:');
        $("#txtArchivo3").text('Especificaciones de Instrucción:');
    }
    else if (giro == "SERVICIO ESPECIALIZADO AEROPORTUARIOS") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Permiso de Operación:');
        $("#txtArchivo3").text('Especificaciones de Operación:');
    }
    else if ((giro == "EXPLOTADOR DE SERVICIOS AÉREOS" && subgiro == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || giro == "SERVICIO ESPECIALIZADO AEROPORTUARIOS" || giro == "AGENTES ACREDITADOS") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Especificaciones de Operación:');
    }
    else if (giro == "AVIACIÓN GENERAL" && subgiro == "AVIACION GENERAL") {
        $("#txtArchivo1").text('Conformidad de Operación:');
        $("#txtArchivo2").text('Aprobación Especifica:');
    }
    else if (giro == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Especificaciones de Instrucción:');
    }
    else if (giro == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL") {
        $("#txtArchivo1").text('Certificado:');
        $("#txtArchivo2").text('Especificaciones de Entrenamiento:');
    }
    else {
        $("#txtArchivo1").text('Certificado / Constancia:');
    }

    $("#ARCHIVO_1").prop("disabled", true);
    $("#ARCHIVO_2").prop("disabled", true);
    $("#ARCHIVO_3").prop("disabled", true);

    $('#FLG_FLAG_RD').bootstrapToggle({
        on: 'Adjuntar Certificado',
        off: 'No adjuntar Certificado'
    });

    $("#FECHA_INICIAL").css("width", "200px").kendoDatePicker();
    $("#FECHA_INICIAL").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_CERTIFICADO").css("width", "200px").kendoDatePicker();
    $("#FECHA_CERTIFICADO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FECHA_CADUCIDAD").css("width", "200px").kendoDatePicker();
    $("#FECHA_CADUCIDAD").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#XID_TIPO_ACTIVIDAD_CERTIFICA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
        }
    });

    $("#XESTADO_CERTIFICACION").css("width", "100%").kendoComboBox({
        filter: "contains"
    });

    $("#XRAP").kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value"
    });

    $("#XHABILITACION").kendoMultiSelect({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value"
    });

    $("#FLG_FLAG_RD").change(function () {
        if ($(this).prop("checked") == true) {
            $("#ARCHIVO_1").prop("disabled", false);
            $("#ARCHIVO_2").prop("disabled", false);
            $("#ARCHIVO_3").prop("disabled", false);
        } else {
            $("#ARCHIVO_1").prop("disabled", true);
            $("#ARCHIVO_2").prop("disabled", true);
            $("#ARCHIVO_3").prop("disabled", true);
        }
        $('#ARCHIVO_1').val('');
        $('#ARCHIVO_2').val('');
        $('#ARCHIVO_3').val('');
    });

    var maxLength = 250;
    $('#OBS_ACTUALIZACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    DatosRapsMultiselect();
    DatosHabilitacionMultiselect();

    $("#FLG_MODIFICA_HABILITACION").click(function () {
        if ($("#FLG_MODIFICA_HABILITACION").is(":checked")) {
            DatosRapsMultiselect();
            DatosHabilitacionMultiselect();
            $(".alert-secundary").show('slow');
        }
        else {
            $(".alert-secundary").hide('slow');
        }
    });

    $("#XTUPA").css("width", "100%").kendoComboBox({
        filter: "contains"
    });
});

function DatosRapsMultiselect() {

    $.ajax({
        datatype: 'json',
        url: '/Certificacion/DatosRaps',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ Id_Certificacion: $("#XCERTIFICACION").val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorEmision", "ulListaErrorEmision", data.errores);
            } else {
                $("#XRAP").data("kendoMultiSelect").value(data.varDatoRap.split(","));
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}


function DatosHabilitacionMultiselect() {

    $.ajax({
        datatype: 'json',
        url: '/Certificacion/DatosHabilitacion',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ Id_Certificacion: $("#XCERTIFICACION").val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorEmision", "ulListaErrorEmision", data.errores);
            } else {
                $("#XHABILITACION").data("kendoMultiSelect").value(data.varDatoHabilitacion.split(","));
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

$("#NUEVA_CERTIFICACION").submit(function (e) {

    $(".valError").removeClass("valError");

    var formData = new FormData(document.getElementById("NUEVA_CERTIFICACION"));

    var totalFile1 = document.getElementById("ARCHIVO_1").files.length;
    var totalFile2 = document.getElementById("ARCHIVO_2").files.length;
    var totalFile3 = document.getElementById("ARCHIVO_3").files.length;

    for (var i = 0; i < totalFile1; i++) {
        var file = document.getElementById("ARCHIVO_1").files[i];
        formData.append("ARCHIVO_1", file);
    }

    for (var i = 0; i < totalFile2; i++) {
        var file = document.getElementById("ARCHIVO_2").files[i];
        formData.append("ARCHIVO_2", file);
    }

    for (var i = 0; i < totalFile3; i++) {
        var file = document.getElementById("ARCHIVO_3").files[i];
        formData.append("ARCHIVO_3", file);
    }

    var lRap = $.trim($("#XRAP").data("kendoMultiSelect").value().join());
    var lHabilitacion = $.trim($("#XHABILITACION").data("kendoMultiSelect").value().join());

    var v_lRap = lRap.split(",");
    var v_lHabilitacion = lHabilitacion.split(",");

    console.log(lRap);
    console.log(lHabilitacion);

    for (var i = 0; i < v_lRap.length; i++) {
        formData.append('lRap', v_lRap[i]);
    }

    for (var i = 0; i < v_lHabilitacion.length; i++) {
        formData.append('lHabilitacion', v_lHabilitacion[i]);
    }

    /*
    var objDataRapAjax = [];
    $.each(lRap.value(), function (index, value) {
        var oDataUtil = {
            XRAP: value
        }
        objDataRapAjax.push(oDataUtil);
    });
    console.log(objDataRapAjax);
    //formData.append("l_Rap", oDataUtil);

    var objDataHabilitacionAjax = [];
    $.each(lHabilitacion.value(), function (index, value) {
        var oDataUtilHab = {
            XHABILITACION: value
        }
        objDataHabilitacionAjax.push(oDataUtilHab);

    });
    console.log(objDataHabilitacionAjax);
    //formData.append("l_Habilitacion", oDataUtilHab);
    */

    e.preventDefault();

    $.ajax({
        type: 'POST',
        url: "/CertificacionFinal/SaveEmision",
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorEmision", "ulListaErrorEmision", data.errores);
            } else {
                location.reload();
            }
            desbloqObject();
        }
    });
});