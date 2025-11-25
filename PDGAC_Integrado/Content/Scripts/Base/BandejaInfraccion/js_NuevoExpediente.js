$(document).ready(function () {
    CargarDatosKendoUi();

    $("#GuardarExpediente").click(function () {

        GuardarExpedientes();

    });

    var maxLength = 250;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });


});


function CargarDatosKendoUi() {

    $("#_XID_TIPO_ARCHIVO_JIAC").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

}

function GuardarExpedientes() {

    var formData = new FormData();

    var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
        formData.append("Documento_Adjunto", file);
    }

    formData.append("XID_INFRACCION", $("#_XID_INFRACCION").val());
    formData.append("XID_TIPO_ARCHIVO_JIAC", $("#_XID_TIPO_ARCHIVO_JIAC").data("kendoComboBox").value());
    formData.append("OBSERVACION", $("#OBSERVACION").val());
    

    $.ajax({
        type: 'POST',
        url: '/BandejaInfraccion/SaveExpediente',
        data: formData,
        datatype: 'json',
        contentType: false,
        processData: false,
        beforeSend: function () {
            $("#GuardarExpediente").prop("disabled", true);
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorExpediente", "ulListaErrorExpediente", data.errores);
            } else {
                
                $(".contenedor").modal("hide");
                $("body").find(".EXPEDIENTE").data('kendoGrid').dataSource.read();
                

            }
            $("#GuardarExpediente").prop("disabled", false);
        }
    });
}