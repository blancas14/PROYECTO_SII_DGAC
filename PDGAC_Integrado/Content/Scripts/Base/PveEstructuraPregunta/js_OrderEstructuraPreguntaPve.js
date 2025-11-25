$(function () {
    $("#listViewEstructuraPreguntaPve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        }
    });

    $("#frmSaveEstructuraPreguntaPve").submit(function (e) {
        e.preventDefault();

        var objData = [];
        $("#listViewEstructuraPreguntaPve li").each(function (index) {
            objData.push({
                XID_ESTRUCTURA_PREGUNTA_PVE: $(this).data("id"),
                NRO_PREGUNTA: (index + 1)
            });
        });

        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            url: "/PveEstructuraPregunta/AjaxOrderEstructuraPreguntaPve",
            data: JSON.stringify(objData),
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