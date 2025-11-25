$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosPrecategorizacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorPrecategorizacion").hide();
    }
    else {
        $("#divErrorPrecategorizacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPrecategorizacion"></ul>');
        errorAddJS("divErrorPrecategorizacion", "ulListaErrorPrecategorizacion", objData)
    }

    return flg;
}


$("#btnRegistrarPrecategorizacion").bind("click", function () {


    if (validDatosPrecategorizacion()) {


        var T_MAE_PRECATEGORIZACION_RAI = {
            ID_PRECATEGORIZACION_RAI: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_PRECATEGORIZACION_RAI: $("#XID_PRECATEGORIZACION_RAI").val().trim()

        }

        console.log(T_MAE_PRECATEGORIZACION_RAI);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PrecategorizacionRai/SavePrecategorizacion',
            type: 'POST',
            data: JSON.stringify({ oPrecategorizacion: T_MAE_PRECATEGORIZACION_RAI }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPrecategorizacion", "ulListaErrorPrecategorizacion", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridPrecategorizacion();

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