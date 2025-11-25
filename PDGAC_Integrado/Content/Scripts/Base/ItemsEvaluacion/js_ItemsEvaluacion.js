$(document).ready(function () {

});

$("#btnRegistrarItem").click(function () {

    var T_GEND_ITEM_GIRO_AREA = {
        ID_ITEM_GIRO_AREA: 0,
        XID_ITEM_GIRO_AREA: $("#XID_ITEM_GIRO_AREA").val(),
        XID_GIRO_AREA_EVALUACION: $("#XID_GIRO_AREA_EVALUACION").val(),
        DESCRIPCION: $("#DESCRIPCION").val(),
        //FLG_ACORDEON: $('#FLG_ACORDEON').is(':checked') == true ? true : false,
        ORDEN: $("#ORDEN").val(),
        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
        ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
        FEC_REG: $("#FEC_REG").val(),
        ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
        FEC_ACT: $("#FEC_ACT").val()
    };

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/GiroAreaEvaluacion/SaveItem',
        type: 'POST',
        data: JSON.stringify({ objItem: T_GEND_ITEM_GIRO_AREA }),
        beforeSend: function () {

        },
        success: function (data) {
            console.log(data);
            if (!data.rpta) {
                errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
            } else {
                location.reload();
            }
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

    
});


