$(document).ready(function () {
   
    $("#XTIPOSERVICIOPA").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#btnUpdateTipoServicio").click(function () {
        if(ValidaUpdate())
        {
            var T_MAE_TIPO_SERVICIO_PA = {
                XTIPOSERVICIOPA: $("#XTIPOSERVICIOPA").data("kendoComboBox").value(),
                XID_AERONAVE_PA: $("#XID_AERONAVE_PA").val()
            }

            $.ajax({
                datatype: 'json',
                url: '/ConsultaInfoAeronave/UpdateTipoServicio',
                type: 'POST',
                contentType: "application/json",
                data: JSON.stringify({
                    o_MAE_TIPO_SERVICIO_PA: T_MAE_TIPO_SERVICIO_PA
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorUpdate", "ulListaErrorUpdate", data.errores);
                    } else {

                        $(".contenedor").modal('hide');
                        
                        $form = $("#form0");
                        $form.submit();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });


        }


    });


});

function ValidaUpdate() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XTIPOSERVICIOPA").data("kendoComboBox").value() == null || $("#XTIPOSERVICIOPA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPOSERVICIOPA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPOSERVICIOPA": [{ ErrorMessage: "Debe seleccionar un tipo de Servicio" }] })
    }

    if (flg) {
        $("#divErrorUpdate").hide();
    }
    else {
        $("#divErrorUpdate").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUpdate"></ul>');
        errorAddJS("divErrorUpdate", "ulListaErrorUpdate", objData)
    }

    return flg;

}