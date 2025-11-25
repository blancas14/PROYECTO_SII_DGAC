$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosFaseVueloRai() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorFaseVueloRai").hide();
    }
    else {
        $("#divErrorFaseVueloRai").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFaseVueloRai"></ul>');
        errorAddJS("divErrorFaseVueloRai", "ulListaErrorFaseVueloRai", objData)
    }

    return flg;
}


$("#btnRegistrarFaseVueloRai").bind("click", function () {


    if (validDatosFaseVueloRai()) {


        var T_MAE_FASE_VUELO_RAI = {
            ID_FASE_VUELO_RAI: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_FASE_VUELO_RAI: $("#XID_FASE_VUELO_RAI").val().trim()

        }

        //console.log(T_MAE_FASE_VUELO_RAI);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/FaseVueloRai/SaveFaseVueloRai',
            type: 'POST',
            data: JSON.stringify({ oFaseVueloRai: T_MAE_FASE_VUELO_RAI }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorFaseVueloRai", "ulListaErrorFaseVueloRai", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridFaseVueloRai();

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