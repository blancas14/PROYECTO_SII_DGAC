$(function () {
    $FRMSAVEESTRUCTURAPREGUNTAPVE = $("#frmSaveEstructuraPreguntaPve");

    $("#ID_FORMATO_PREGUNTA_PVE", $FRMSAVEESTRUCTURAPREGUNTAPVE).css("width", "100%").kendoDropDownList();

    $("#frmSaveEstructuraPreguntaPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_ESTRUCTURA_PREGUNTA_PVE: $("#XID_ESTRUCTURA_PREGUNTA_PVE", this).val(),
            XID_ESTRUCTURA_SECCION_PVE: $("#XID_ESTRUCTURA_SECCION_PVE", this).val(),
            ID_FORMATO_PREGUNTA_PVE: $("#ID_FORMATO_PREGUNTA_PVE", this).val(),
            DESCRIPCION: $("#DESCRIPCION", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveEstructuraPregunta/AjaxSaveEstructuraPreguntaPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEstructuraPreguntaPve", data.Errors);
                } else {
                    buildPartialEstructuraPartePve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});