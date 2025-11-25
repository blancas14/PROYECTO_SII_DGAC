$(document).ready(function () {
    $(window).load(function () {

    });

    $("#XID_ESPECIALIDAD").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        placeholder:"[SELECCIONE]",
        change: function (e) {

        }

    });


    $("#btnRegistrar").click(function () {

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DireccionCoordinacion/SaveEspecialidades',
            type: 'POST',
            data: JSON.stringify({
                XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
                XID_ESPECIALIDAD: $("#XID_ESPECIALIDAD").data("kendoMultiSelect").value().join()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargaDireccionCoordinaciones();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    });

});