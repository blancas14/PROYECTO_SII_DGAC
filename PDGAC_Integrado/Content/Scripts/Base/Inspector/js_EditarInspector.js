$(document).ready(function () {
    

    

});

$("#RegistrarInspector").submit(function (e) {
    e.preventDefault();

    if ($("#XIDINSPECTOR").val().trim() == "") {
        RegistrarInspector();
    } else {
        ActualizaInspector();
    }
});


function RegistrarInspector() {
    if (validDatosInspector()) {

        var T_GENM_INSPECTOR = {
            XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val().trim(),
            XIDINSPECTOR: $("#XIDINSPECTOR").val().trim(),
            XID_DIRECCION_MTC: $("#XID_DIRECCION_MTC").data("kendoComboBox").value(),
            XID_COORDINACION_TECNICA: $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value(),
            RESOLUCION_DIRECTORIAL: $("#RESOLUCION_DIRECTORIAL").val().trim()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Inspector/SaveInspector',
            type: 'POST',
            data: JSON.stringify({ objInspector: T_GENM_INSPECTOR}),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorInspector", "ulListaErrorInspector", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    $("body").find("#GridInspector").data('kendoGrid').dataSource.read();
                    $("body").find("#GridInspector").data('kendoGrid').refresh();
                    //CargarGridInspector();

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

function ActualizaInspector() {

        var T_GENM_INSPECTOR = {
            XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val().trim(),
            XIDINSPECTOR: $("#XIDINSPECTOR").val().trim(),
            RESOLUCION_DIRECTORIAL: $("#RESOLUCION_DIRECTORIAL").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Inspector/SaveInspector',
            type: 'POST',
            data: JSON.stringify({ objInspector: T_GENM_INSPECTOR}),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorInspector", "ulListaErrorInspector", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    $("body").find("#GridInspector").data('kendoGrid').dataSource.read();
                    $("body").find("#GridInspector").data('kendoGrid').refresh();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

}

function ResetTextBox() {
    $("#XID_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").val("");
    $("#FULLNAME_PERSONA_NATURAL").prop("readonly", false);
}

function validDatosInspector() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_PERSONA_NATURAL").val().trim() == "") {
        flg = false;
        objData.push({ "FULLNAME_PERSONA_NATURAL": [{ ErrorMessage: "Debe ingresar a la persona natural" }] })
    }
    if ($("#XID_DIRECCION_MTC").data("kendoComboBox").value() == null || $("#XID_DIRECCION_MTC").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_DIRECCION_MTC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_DIRECCION_MTC": [{ ErrorMessage: "Debe seleccionar la dirección a la que pertenece" }] })
    }

    if ($("#XID_COORDINACION_TECNICA").data("kendoComboBox").value() == null || $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_COORDINACION_TECNICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_COORDINACION_TECNICA": [{ ErrorMessage: "Debe seleccionar la coordinacion técnica a la que pertenece" }] })
    }


    if (flg) {
        $("#divErrorInspector").hide();
    }
    else {
        $("#divErrorInspector").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInspector"></ul>');
        errorAddJS("divErrorInspector", "ulListaErrorInspector", objData)
    }

    return flg;
}