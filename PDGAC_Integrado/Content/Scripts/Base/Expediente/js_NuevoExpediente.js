$(document).ready(function () {
    CargarDatosKendoUi();

    $("#GuardarExpediente").click(function () {

        GuardarExpedientes();




        //$(".valError").removeClass("valError");
        //var objData = [];
        //var flg = true;

        //if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        //    flg = false;
        //    $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        //    objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar una licencia" }] })

        //}

        //if ($("#NombreArchivo").val().trim() == "") {
        //    flg = false;
        //    objData.push({ "NombreArchivo": [{ ErrorMessage: "Debe ingresar un nombre de archivo" }] })
        //}


        //if (flg == true) {
        //    objData.push({ "FECHA_PRORROGA": [{ ErrorMessage: "Permiso denegado para guardar archivo" }] })
        //}



        //$("#divErrorExpediente").hide();
        //$("#divErrorExpediente").html('<strong>No se puede grabar</strong><ul id="ulListaErrorExpediente"></ul>');
        //errorAddJS("divErrorExpediente", "ulListaErrorExpediente", objData)

    });
});


function CargarDatosKendoUi() {

    $("#XID_TIPO_EXPEDIENTE_LIC").css({ "width": "100%", "height": "auto" }).kendoComboBox({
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

    formData.append("XID_EXPEDIENTE_LICENCIA", $("#XID_EXPEDIENTE_LICENCIA").val());
    formData.append("XID_PERSONAL_AERONAUTICO", $("#XID_PERSONAL_AERONAUTICO").val());
    formData.append("NRO_LEGAJO", $("#NRO_LEGAJO").val());
    formData.append("XID_LICENCIA", $("#XID_LICENCIA").val());
    formData.append("XID_TIPO_LICENCIA", $("#XID_TIPO_LICENCIA").val());
    formData.append("RUTA", $("#RUTA").val());
    formData.append("NOMBRE_ARCHIVO", $("#NOMBRE_ARCHIVO").val());
    formData.append("XID_TIPO_EXPEDIENTE_LIC", $("#XID_TIPO_EXPEDIENTE_LIC").val());

    $.ajax({
        type: 'POST',
        url: '/Expediente/SaveExpediente',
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
                //$("#gridLicencias").data('kendoGrid').dataSource.read();
                //$("#gridLicencias").data('kendoGrid').refresh();
            }
            $("#GuardarExpediente").prop("disabled", false);
        }
    });
}