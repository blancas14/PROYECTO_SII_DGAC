$(document).ready(function () {

    $("#FECHA_REVISION").css("width", "100%").kendoDatePicker();
    $("#REVISION").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $("#ID_TIPO_FORMATO_AMBIENTAL").kendoComboBox({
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

    $("#btnRegFormato").click(function () {
        saveFormato();
    });
    
    $("#btnRegFormatoRevision").click(function () {
        saveRevisionAmbiental();
    });

});

function saveFormato() {

    if (validFormato()) {

        var T_GENM_FORMATO_AMBIENTAL = {
            XID_FORMATO_AMBIENTAL: $("#XID_FORMATO_AMBIENTAL").val().trim(),
            CODIGO: $("#CODIGO_FORMATO").val().trim(),
            NOMBRE_FORMATO: $("#NOMBRE_FORMATO").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val(),
            ID_TIPO_FORMATO_AMBIENTAL: $("#ID_TIPO_FORMATO_AMBIENTAL").data("kendoComboBox").value(),            
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false            
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/FormatoAmbiental/SaveFormato',
            type: 'POST',
            data: JSON.stringify({ objFormato: T_GENM_FORMATO_AMBIENTAL }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridFormato();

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

function saveRevisionAmbiental() {

    if (validFormato()) {

        var T_GENM_FORMATO_AMBIENTAL = {
            XID_FORMATO_AMBIENTAL: $("#XID_FORMATO_AMBIENTAL").val().trim(),
            CODIGO: $("#CODIGO_FORMATO").val().trim(),
            NOMBRE_FORMATO: $("#NOMBRE_FORMATO").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val(),
            ID_TIPO_FORMATO_AMBIENTAL: $("#ID_TIPO_FORMATO_AMBIENTAL").data("kendoComboBox").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/FormatoAmbiental/SaveFormatoRev',
            type: 'POST',
            data: JSON.stringify({ objFormato: T_GENM_FORMATO_AMBIENTAL }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridFormato();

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

function validFormato() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#CODIGO_FORMATO").val().trim() == "") {
        flg = false;
        objData.push({ "CODIGO_FORMATO": [{ ErrorMessage: "Debe ingresar el código" }] })
    }

    if ($("#NOMBRE_FORMATO").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRE_FORMATO": [{ ErrorMessage: "Debe ingresar el nombre" }] })
    }

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }

    if ($("#REVISION").val().trim() == "") {
        flg = false;
        objData.push({ "REVISION": [{ ErrorMessage: "Debe ingresar el número de la revisión" }] })
    }

    if ($("#FECHA_REVISION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_REVISION").parents("span").addClass("valError");
        objData.push({ "FECHA_REVISION": [{ ErrorMessage: "Debe ingresar una fecha de revisión" }] })
    }

    if ($("#ID_TIPO_FORMATO_AMBIENTAL").data("kendoComboBox").value() == null || $("#ID_TIPO_FORMATO_AMBIENTAL").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_FORMATO_AMBIENTAL_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_FORMATO_AMBIENTAL": [{ ErrorMessage: "Debe seleccionar el tipo de formato" }] })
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