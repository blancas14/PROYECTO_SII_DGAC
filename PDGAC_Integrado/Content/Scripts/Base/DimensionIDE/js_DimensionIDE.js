$(document).ready(function () {

    
    $("#btnRegistrar").click(function () {
        save();
    });


});


function save() {

    if (valida()) {

        var T_MAE_DIMENSION_IDE = {
            XID_DIMENSION_IDE: $("#XID_DIMENSION_IDE").val().trim(),
            DESCRIPCION_DIMENSION: $("#DESCRIPCION_DIMENSION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DimensionIDE/SaveDimensionIDE',
            type: 'POST',
            data: JSON.stringify({ objDimension: T_MAE_DIMENSION_IDE }),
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


    if ($("#DESCRIPCION_DIMENSION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_DIMENSION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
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