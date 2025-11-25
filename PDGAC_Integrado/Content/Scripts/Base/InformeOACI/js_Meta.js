$(document).ready(function () {

    var aaaa = $("#DESC_ANIO").val();
    var mm = $("#ID_MES").val();

    var metact = $("#FLG_META_CT").val();
    var metadl = $("#FLG_META_DL").val();
    
    $("#FECHA_META_INICIO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, (mm -1), 1),
        //max: new Date(aaaa, 12, 0),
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

    /*
    $("#FECHA_META_FINAL").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, 12, 0),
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
    */

    
    $("#FECHA_META_FINAL").css("width", "100%").kendoDatePicker();

    $("#btnSaveMeta").click(function () {

        if (validaMeta()) {
            if (validFechas()) {
                SaveMeta();
                //addActividad();      
            }
        }

    });

});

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

function SaveMeta() {

    //Datos Informe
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
        XID_META_OACI: $("#XID_META_OACI").val(),
        XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
        XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
        META: $("#META").val(),        
        FECHA_META_INICIO: $("#FECHA_META_INICIO").data("kendoDatePicker").value(),
        FECHA_META_FINAL: $("#FECHA_META_FINAL").data("kendoDatePicker").value(),
        FLG_COORDINADOR: $('#FLG_META_CT').val() == "True" ? "1" : "0",
        FLG_DIRECTOR: $('#FLG_META_DL').val() == "True" ? "1" : "0"
    };
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InformeOACI/SaveMeta',
        type: 'POST',
        data: JSON.stringify({ objInforme: T_GENM_INFORME_OACI, objMeta: T_GENM_META_OACI }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMeta", "ulListaErrorMeta", data.errores);
                desbloqObject();
            } else {
                $(".contenedor").modal('hide');

                //$("#XID_INFORME_OACI").val(data.Id_Informe);
                if ($('#FLG_META_DL').val() == "True") {
                    url = "/InformeOACI/IndexDL?Index=" + data.Id_Informe;
                }else{
                    if ($('#FLG_META_CT').val() == "True") {
                        url = "/InformeOACI/Index?Index=" + data.Id_Informe;
                    } else {
                        if ($('#FLG_META_USER').val() == "True") {
                            url = "/InformeOACI/IndexUser?Index=" + data.Id_Informe;
                        } /*else {
                            url = "/InformeOACI/Index?Index=" + data.Id_Informe;
                        }*/
                    }
                }
                
                
                window.location = url;

                //$('#gridMeta').data('kendoGrid').dataSource.read();
                //$("#gridMeta").data("kendoGrid").refresh();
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
