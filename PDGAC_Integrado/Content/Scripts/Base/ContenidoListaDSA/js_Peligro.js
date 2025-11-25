$(document).ready(function () {



    $("#XID_PELIGRO_RBS").css("width", "100%").kendoComboBox({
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



    $("#l_T_MAE_ESTADO_RBS_Idx").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });
    
});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }


    if (flg) {
        $("#divErrorUmbral").hide();
    }
    else {
        $("#divErrorUmbral").html('<strong>No se puede grabar</strong><ul id="ulListaErrorUmbral"></ul>');
        errorAddJS("divErrorUmbral", "ulListaErrorUmbral", objData)
    }

    return flg;
}

$("#btnRegistrar").click(function () {
    
        var T_GENM_CODIGO_PELIGRO_RBS = {
            XID_CODIGO_PELIGRO_RBS: $("#XID_CODIGO_PELIGRO_RBS").val(),
            XID_CONTENIDO_LISTA_DSA: $("#XID_CONTENIDO_LISTA_DSA").val(),
            XID_PELIGRO_RBS: $("#XID_PELIGRO_RBS").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            XID_ESTADO_RBS: $("#l_T_MAE_ESTADO_RBS_Idx").data("kendoMultiSelect").value().join(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val()
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaDSA/SavePeligro',
            type: 'POST',
            data: JSON.stringify({ objDatos: T_GENM_CODIGO_PELIGRO_RBS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorPeligro", "ulListaErrorPeligro", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    window.location = '/ContenidoListaDSA/Index?Index=' + data.listaverificacion;
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    


});