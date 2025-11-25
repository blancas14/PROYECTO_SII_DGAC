$(function () {
    $("#frmSaveInspectorCard").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_INSPECTOR_CARD: $("#XID_INSPECTOR_CARD", this).val(),
            XID_INSPECTOR_DGAC: $("#XID_INSPECTOR_DGAC", this).val(),
            COMENTARIO: $("#COMENTARIO", this).val()
        };

        bootbox.confirm('<i class="fa fa-exclamation"></i><h2>¿Está seguro de que desea recuperar esta credencial?</h2>', function (result) {
            if (result) {
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/InspectorCard/AjaxRecoverInspectorCard",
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