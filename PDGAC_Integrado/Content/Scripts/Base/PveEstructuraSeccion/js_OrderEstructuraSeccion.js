$(function () {
    $("#listViewEstructuraSeccionPve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        }
    });

    $("#frmSaveEstructuraSeccionPve").submit(function (e) {
        e.preventDefault();

        var objData = [];
        $("#listViewEstructuraSeccionPve li").each(function (index) {
            objData.push({
                XID_ESTRUCTURA_SECCION_PVE: $(this).data("id"),
                NRO_SECCION: (index + 1)
            });
        });

        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            url: "/PveEstructuraSeccion/AjaxOrderEstructuraSeccionPve",
            data: JSON.stringify(objData),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEstructuraSeccionPve", data.Errors);
                } else {
                    buildPartialEstructuraPartePve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});