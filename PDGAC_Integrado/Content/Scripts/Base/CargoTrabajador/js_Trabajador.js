$(function () {
    $FRMSAVECARGOTRABAJADOR = $("#frmSaveCargoTrabajador");

    var maxLength = 250;

    $("#DESCRIPCION", $FRMSAVECARGOTRABAJADOR).keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $("#chars", $FRMSAVECARGOTRABAJADOR).html(length + " caracteres restantes");
    });

    $("#frmSaveCargoTrabajador").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_CARGO_DGAC: $("#XID_CARGO_DGAC", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            ID_TIPO_CARGO_DGAC: $('[name="ID_TIPO_CARGO_DGAC"]:checked', this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/CargoTrabajador/SaveCargoTrabajador",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveCargoTrabajador", data.Errors);
                } else {
                    buildGridCargoTrabajador();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});