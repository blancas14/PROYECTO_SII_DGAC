$(function () {
    $FRMSAVESCORECOMLINGPVE = $("#frmSaveScoreComlingPve");

    $("#COLOR_FONDO", $FRMSAVESCORECOMLINGPVE).css("width", "100%").kendoColorPicker({
        value: "#FFFFFF",
        buttons: false
    });

    $("#frmSaveScoreComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_SCORE_COMLING_PVE: $("#XID_SCORE_COMLING_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            RANGO_MIN: $("#RANGO_MIN", this).val(),
            RANGO_MAX: $("#RANGO_MAX", this).val(),
            COLOR_FONDO: $("#COLOR_FONDO", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };
        
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveScoreComling/AjaxSaveScoreComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveScoreComlingPve", data.Errors);
                } else {
                    buildGridScoreComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});