$(document).ready(function () {

    $("#ID_GIROS").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#ID_GIROS").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }

        }
    });

    $("#COLOR").kendoColorPicker({
        //palette: "websafe"
    });

    $("#btnRegistrar").click(function () {
        save();
    });


});


function save() {

    if (valida()) {

        var T_MAE_TIPO_INSPECCION_MEDICO = {
            XID_TIPO_INSPECCION_MEDICO: $("#XID_TIPO_INSPECCION_MEDICO").val().trim(),
            DESCRIPCION: $("#DESCRIPCION_MEDICO").val().trim(),
            XID_GIRO: $("#ID_GIROS").data("kendoMultiSelect").value().join(),
            COLOR: $("#COLOR").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoInspMedico/SaveTipoInspMedico',
            type: 'POST',
            data: JSON.stringify({ objTipoInspMedico: T_MAE_TIPO_INSPECCION_MEDICO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGrid();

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

function valida() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#DESCRIPCION_MEDICO").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_MEDICO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }


    if ($("#ID_GIROS").data("kendoMultiSelect").value() == null || $("#ID_GIROS").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_GIROS_taglist ID_GIROS_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_GIROS": [{ ErrorMessage: "Debe seleccionar un giro" }] })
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