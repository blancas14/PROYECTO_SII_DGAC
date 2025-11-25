$(function () {
    $FRMSAVESIPLAP = $("#frmSaveSIPLAP");

    $("#XID_PERSONAL_AERONAUTICO", $FRMSAVESIPLAP).not("[type=hidden]").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_PERSONAL_AERONAUTICO",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#frmSaveSIPLAP").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_SIPLAP: $("#XID_SIPLAP", this).val(),
            XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO", this).val(),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/BandejaSIPLAP/AjaxSaveSIPLAP",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveSIPLAP", data.Errors);
                } else {
                    buildGridBandejaSIPLAP();
                    $("#contenedor").modal('hide');
                }
                desbloqObject();
            }
        });
    });
});