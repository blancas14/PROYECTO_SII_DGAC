$(function () {
    $("#listViewEstructuraPartePve").kendoSortable({
        disabled: ".disabled",
        placeholder: function (element) {
            return element.clone().addClass("k-state-hover").css("opacity", 0.65);
        }
    });

    $("#frmSaveEstructuraPartePve").submit(function (e) {
        e.preventDefault();

        var objData = [];
        $("#listViewEstructuraPartePve li").each(function (index) {
            objData.push({
                XID_ESTRUCTURA_PARTE_PVE: $(this).data("id"),
                NRO_PARTE: (index + 1)
            });
        });

        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            url: "/PveEstructuraParte/AjaxOrderEstructuraPartePve",
            data: JSON.stringify(objData),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEstructuraPartePve", data.Errors);
                } else {
                    buildPartialEstructuraPartePve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});