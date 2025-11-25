$(document).ready(function () {


    $("#btnRegistrar").click(function () {
        save();
    });


});


function save() {

    if (valida()) {

        var T_MAE_SUBDIMENSION_IDE = {
            XID_SUBDIMENSION_IDE: $("#XID_SUBDIMENSION_IDE").val().trim(),
            DESCRIPCION_SUBDIMENSION: $("#DESCRIPCION_SUBDIMENSION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DimensionIDE/SaveSubDimensionIDE',
            type: 'POST',
            data: JSON.stringify({ objSubDimension: T_MAE_SUBDIMENSION_IDE }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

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


    if ($("#DESCRIPCION_SUBDIMENSION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_SUBDIMENSION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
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