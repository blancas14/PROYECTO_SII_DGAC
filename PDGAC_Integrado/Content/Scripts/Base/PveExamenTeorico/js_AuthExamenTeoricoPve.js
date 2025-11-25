$(function () {
    $("#frmAuthExamenTeoricoPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EXAMEN_TEORICO_PVE: $("#XID_EXAMEN_TEORICO_PVE", this).val(),
            DOCUMENTO_RECLAMO: $("#DOCUMENTO_RECLAMO", this).val(),
            NOTA_ANTERIOR: $("#NOTA_ANTERIOR", this).val(),
            NOTA_ACTUAL: $("#NOTA_ACTUAL", this).val(),
            ANOTACIONES: $("#ANOTACIONES", this).val()
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveExamenTeorico/AjaxAuthExamenTeoricoPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.Rpta) {
                    showErrorModelState("frmAuthExamenTeoricoPve", data.Errors);
                } else {
                    buildGridExamenTeoricoPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});