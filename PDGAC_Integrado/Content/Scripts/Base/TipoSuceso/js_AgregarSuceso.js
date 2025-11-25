$(document).ready(function () {

    $(".kComboBox").css("width", "100%").kendoComboBox({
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
        $("#divErrorProceso").hide();
    }
    else {
        $("#divErrorProceso").html('<strong>No se puede grabar</strong><ul id="ulListaErrorProceso"></ul>');
        errorAddJS("divErrorProceso", "ulListaErrorProceso", objData)
    }

    return flg;
}


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {
        
        var T_MAE_TITULO_SUCESO_NO = {
            ID_TITULO_SUCESO_NO: $("#ID_TITULO_SUCESO_NO").val(),
            ID_TIPO_SUCESO_NO: $("#ID_TIPO_SUCESO_NO").val(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_CATEGORIA_ADRED: $("#ID_CATEGORIA_ADRED").val(),
            ID_EVENTO_SUCESO: $("#ID_EVENTO_SUCESO").val(),
            ID_TITULO_ORIGEN: $("#ID_TITULO_ORIGEN").val(),
            FLG_BOTON: $("#FLG_BOTON").val()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoSuceso/SaveAgregarSuceso',
            type: 'POST',
            data: JSON.stringify({ objSuceso: T_MAE_TITULO_SUCESO_NO }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorProceso", "ulListaErrorProceso", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    var idx = $("#ID_TITULO_ORIGEN").val();
                    //console.log(idx);
                    $('ul.list-group li.classactive_' + idx).click();

                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }
});