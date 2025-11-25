$(document).ready(function () {



});

$("#BtnSaveDatosComplementarios").bind("click", function () {


    var T_GEND_DETALLE_INFRACCION = {
            ID_INFRACCION: 0,
            ID_DETALLE_INFRACION:0, 
            DATO_OBSERVACION: $("#DATO_OBSERVACION").val().trim(),
            XID_INFRACCION: $("#XID_INFRACCION").val().trim(),
            XID_DETALLE_INFRACCION: $("#XID_DETALLE_INFRACCION1").val()
        }

    console.log(T_GEND_DETALLE_INFRACCION);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/BandejaInfraccion/SaveDatosComplementarios',
            type: 'POST',
            data: JSON.stringify({ objDetalleInfraccion: T_GEND_DETALLE_INFRACCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorDatos", "ulListaErrorDatos", data.errores);
                } else {

                    $("#contenedor2").modal('hide');
                    cargarGridRuta();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    
});





