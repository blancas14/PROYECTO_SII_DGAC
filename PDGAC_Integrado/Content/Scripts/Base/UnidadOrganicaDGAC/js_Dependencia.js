$(document).ready(function () {

});

$("#btnRegistrarDependencia").click(function () {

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
            url: '/UnidadOrganicaDGAC/SaveDependencia',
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
    });


