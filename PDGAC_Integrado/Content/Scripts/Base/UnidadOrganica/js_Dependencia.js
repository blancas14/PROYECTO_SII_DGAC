$(document).ready(function () {

});

function validDatosDependencia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (!$.isNumeric($("#ORDEN").val())) {
        flg = false;
        objData.push({ "ORDEN": [{ ErrorMessage: "Debe ingresar un orden valido" }] })
    }
    if (flg) {
        $("#divErrorTipoSancion").hide();
    }
    else {
        $("#divErrorMenu").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMenu"></ul>');
        errorAddJS("divErrorMenu", "ulListaErrorMenu", objData)
    }

    return flg;
}

$("#btnRegistrarDependencia").click(function () {

    if (validDatosDependencia()) {
        var objDependencia = {
            ID_UNIDAD_ORGANICA: $("#ID_UNIDAD_ORGANICA").val(),
            XID_UNIDAD_ORGANICA: $("#XID_UNIDAD_ORGANICA").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            FLG_ACORDEON: $('#FLG_ACORDEON').is(':checked') == true ? true : false,
            ORDEN: $("#ORDEN").val(),
            ID_UNIDAD_ORIGEN: 0,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
            FEC_REG: $("#FEC_REG").val(),
            ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
            FEC_ACT: $("#FEC_ACT").val()
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/UnidadOrganica/SaveDependencia',
            type: 'POST',
            data: JSON.stringify({ objDependencia: objDependencia }),
            beforeSend: function () {

            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
                } else {
                    window.location = data.url;
                }
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
    }
});


