$(document).ready(function () {

    
    $("#JEFATURA").submit(function (e) {

        var formData = new FormData(document.getElementById("JEFATURA"));

        e.preventDefault();
        $.ajax({
            type: 'POST',
            url: "/DireccionCoordinacion/SaveJefatura",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorTrabajador", "ulListaErrorTrabajador", data.errores);
                } else {
                    $('.contenedor').modal('hide');
                    CargaJefatura()
                }
                desbloqObject();
            }
        });
        
    });
    

    $("#XSITUACION").css("width", "100%").kendoComboBox({
        dataTextField: "text",
        dataValueField: "value",
        placeholder: "[SELECCIONE]",
        filter: "contains",
        change: function (e) {
            $("#divErrorTrabajador").hide();
            $("#FLG_ENCARGATURA").prop("checked", false);
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            if(cmb.value() == "2")
            {
                $("#div_Encargatura").hide();
                $("#FLG_ENCARGATURA").prop("checked", false);
            }
            else {
                $("#div_Encargatura").show();
            }
            
        }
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
    $("#btnSaveJefe").show();
}

