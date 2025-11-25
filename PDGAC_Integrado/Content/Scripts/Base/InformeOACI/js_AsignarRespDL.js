$(document).ready(function () {

    var aaaa = $("#DESC_ANIO").val();
    var mm = $("#ID_MES").val();
    var OtraDificultad = $("#ID_OTRA_DIFICULTAD").val();
    var FlgModificar = $("#FLG_MODIFICAR").val();
    var IdActividad = $("#XID_ACTIVIDAD_OACI").val();
    console.log(IdActividad);
    console.log(FlgModificar);

    var start = $("#FECHA_PROGRAMA_INICIO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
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
            
        }
    }).data("kendoDatePicker");


    $("#btnSaveResponsable").click(function () {

        if (validaAsignacion()) {
            //if (validaCumple()) {
            SaveActividad();
            //}
        }

    });

    //$("#ID_EST_ACTIVIDAD_OACI").data("kendoComboBox").enable(false);


});

function validaAsignacion() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#META").val() == "") {
        flg = false;
        $("#META").parents("span").addClass("valError");
        objData.push({ "META": [{ ErrorMessage: "Debe ingresar la meta" }] })
        $("#META").focus();
    }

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
        $("#divErrorProgramar").hide();
    }
    else {
        $("#divErrorProgramar").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProgramar"></ul>');
        errorAddJS("divErrorProgramar", "ulListaErrorProgramar", objData)
    }

    return flg;
}


function SaveActividad() {
    
    var T_GENM_INFORME_OACI = {
        XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
        XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
        XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
        XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
        ID_MES: $("#ID_MES").val(),
        FECHA_INFORME_INICIO: $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value(),
        FECHA_INFORME_FINAL: $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value(),
        DESC_ANIO: $("#DESC_ANIO").val(),
        DESC_DIRECCION_MTC: $("#divDireccion p").html(),
        DESC_COORDINACION: $("#divCT p").html(),
        NOMBRES: $("#divNombre p").html() + ' ' + $("#divApPaterno p").html() + ' ' + $("#divApMaterno p").html(),
        DESC_MES: $("#ID_MES").data("kendoComboBox").text(),
        ID_SEGUIMIENTO_OACI: 1
    }

    var T_GENM_META_OACI = {
        FLG_COORDINADOR: 1,
        FLG_DIRECTOR: 0
    };
    
    var oActividad = {
        XID_ACTIVIDAD_OACI: $("#XID_ACTIVIDAD_OACI").val(),
        XID_META_OACI: $("#XID_META_OACI").val(),
        ACTIVIDAD: $("#ACTIVIDAD").val(),
        ENTREGABLE: $("#ENTREGABLE").val(),
        FECHA_PROGRAMA_INICIO: $("#FECHA_PROGRAMA_INICIO").data("kendoDatePicker").value(),
        FECHA_PROGRAMA_FINAL: $("#FECHA_PROGRAMA_FINAL").data("kendoDatePicker").value()
    };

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

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InformeOACI/SaveAsignaResp',
        type: 'POST',
        data: JSON.stringify({ objInforme: T_GENM_INFORME_OACI, objMeta: T_GENM_META_OACI, objActividad: oActividad, l_Trabajador: l_trabajador }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorSubActividad", "ulListaErrorSubActividad", data.errores);
                desbloqObject();
            } else {
                $(".contenedor").modal('hide');
                $('#gridMeta').data('kendoGrid').dataSource.read();
                $("#gridMeta").data("kendoGrid").refresh();
                desbloqObject();

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}


var maxLength = 4000;
$('#META').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsMeta').text(length + ' caracteres restantes');
});

$('#ACTIVIDAD').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsActividad').text(length + ' caracteres restantes');
});

$('#ENTREGABLE').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#charsEntregable').text(length + ' caracteres restantes');
});
