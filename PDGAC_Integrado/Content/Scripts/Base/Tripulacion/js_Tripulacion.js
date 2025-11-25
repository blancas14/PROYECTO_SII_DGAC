$(document).ready(function () {

    $("#XID_TIPO_FUNCION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });


    if ($("#DESCRIPCION").val().length == 0) {
        $("#DESCRIPCION").focus();
    }
});

function validDatosTripulacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }

    if ($("#XID_TIPO_FUNCION").data("kendoComboBox").value() == null || $("#XID_TIPO_FUNCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_FUNCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_FUNCION": [{ ErrorMessage: "Debe seleccionar el tipo de función" }] })
    }

    if (flg) {
        $("#divErrorTripulacion").hide();
    }
    else {
        $("#divErrorTripulacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTripulacion"></ul>');
        errorAddJS("divErrorTripulacion", "ulListaErrorTripulacion", objData)
    }

    return flg;
}


$("#btnRegistrarTripulacion").bind("click", function () {
    console.log(1);
    if (validDatosTripulacion()) {
        console.log(2);
        var T_MAE_TRIPULACION = {
            ID_TRIPULACION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            SIGLA: $("#SIGLA").val().trim(),
            XID_TIPO_FUNCION: $("#XID_TIPO_FUNCION").data("kendoComboBox").value(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TRIPULACION: $("#XID_TRIPULACION").val().trim()

        }

        console.log(T_MAE_TRIPULACION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Tripulacion/SaveTripulacion',
            type: 'POST',
            data: JSON.stringify({ objTripulacion: T_MAE_TRIPULACION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorTripulacion", "ulListaErrorTripulacion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridTripulacion();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }
});