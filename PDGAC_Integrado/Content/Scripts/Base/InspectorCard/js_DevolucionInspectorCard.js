$(function () {
    $FRMSAVEINSPECTORCARD = $("#frmSaveInspectorCard");

    $("#signatureInspectorCard").jSignature({ width: 250, height: 200, color: "#000000", lineWidth: 3, "background-color": "#BDBDBD" });

    $(".refresh", $FRMSAVEINSPECTORCARD).click(function (e) {
        $("#signatureInspectorCard").jSignature("clear");
    });

    $("#frmSaveInspectorCard").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_INSPECTOR_CARD: $("#XID_INSPECTOR_CARD", this).val(),
            XURL_FIRMA_DEVOLUCION: $("#signatureInspectorCard").jSignature("getData", "native").length == 0
                ? ""
                : $("#signatureInspectorCard").jSignature("getData", "image")[1]   
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea recibir conforme esta credencial?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/InspectorCard/AjaxDevolucionInspectorCard",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            showErrorModelState("frmSaveInspectorCard", data.Errors);
                        }
                        else {
                            buildGridInspectorCard();
                            $("#contenedor").modal("hide");
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});