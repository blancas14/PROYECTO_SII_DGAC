$(document).ready(function () {
    $("#XCARGO").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    if ($.trim($("#XID_FIRMA_RESPONSABLE_DGAC").val()).length > 0)
    {
        $("#div_InfoColaborador").show();
        _GetInfoColaborador($("#XID_USUARIO").val());
        $("#FULL_NAME_PERSONA_NATURAL").prop("readonly", true);
        $("#btnSaveFirmaResposableDgac").hide();
    }

    $("#JEFATURA").submit(function (e) {
        var formData = new FormData(document.getElementById("JEFATURA"));
        var totalFileFirma = document.getElementById("avatar_firma").files.length;

        for (var i = 0; i < totalFileFirma; i++) {
            var file = document.getElementById("avatar_firma").files[i];
            formData.append("Firma_Adjunto", file);
        }

        e.preventDefault();
        $.ajax({
            type: 'POST',
            url: "/PvGestionMaestros/SaveFirmaResponsableDgac",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorFirmaResponsableDgac", "ulListaErrorFirmaResponsableDgac", data.errores);
                } else {
                    $(location).attr("href", "/PvGestionMaestros/FirmaResponsableDgac"); º
                }
                desbloqObject();
            }
        });
    });
});

function ResetTextBox() {
    $("#FULL_NAME_PERSONA_NATURAL").prop("readonly", false);
    $("#FULL_NAME_PERSONA_NATURAL").val('');
    $("#FULL_NAME_PERSONA_NATURAL").focus();
    $("#XID_USUARIO").val('');
    $("#div_InfoColaborador").hide();
    $(".fileinput-remove").click();
    $("#ARCHIVO_FIRMA").attr("src", "/Content/images/default-thumbnail.jpg");
    $("#XCARGO").data("kendoComboBox").value('');
    $("#btnSaveFirmaResposableDgac").show();
}