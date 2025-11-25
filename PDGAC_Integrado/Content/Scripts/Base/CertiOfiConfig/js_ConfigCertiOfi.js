$(function () {
    $("#frmUpdateConfiguracionCertiOfi").submit(function (e) {
        e.preventDefault();
        console.log($("#ADJUNTO_CONFIG_CERTI_OFI"))
        var XID_CONFIGURACION_CERTI_OFI = $("#XID_CONFIGURACION_CERTI_OFI").val();
        var NOMBRE = $("#NOMBRE").val();
        var DESCRIPCION = $("#DESCRIPCION").val();
        var ADJUNTO_CONFIG_CERTI_OFI = ($("#ADJUNTO_CONFIG_CERTI_OFI")[0].files.length == 0)
            ? null
            : $("#ADJUNTO_CONFIG_CERTI_OFI")[0].files[0];

        var formData = new FormData;
        formData.append("XID_CONFIGURACION_CERTI_OFI", XID_CONFIGURACION_CERTI_OFI);
        formData.append("NOMBRE", NOMBRE);
        formData.append("DESCRIPCION", DESCRIPCION);
        formData.append("ADJUNTO_CONFIG_CERTI_OFI", ADJUNTO_CONFIG_CERTI_OFI);

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/CertiOfiConfig/AjaxSaveConfiguracionCertiOfi",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                if (!data.Rpta) {
                    errorAddModelState("divError", "ulListaError", data.Errors);
                    return;
                }
                $(location).prop("href", "/CertiOfiConfig/Index");
            }
        });
    });
});