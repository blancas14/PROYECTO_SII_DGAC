$(document).ready(function () {

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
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
        $("#divErrorRegistro").hide();
    }
    else {
        $("#divErrorRegistro").html('<strong>No se puede grabar</strong><ul id="ulListaErrorRegistro"></ul>');
        errorAddJS("divErrorRegistro", "ulListaErrorRegistro", objData)
    }

    return flg;
}


$("#btnRegistrar").bind("click", function () {


    if (validDatos()) {

        
        var T_MAE_ESFERA_INSTRUCCION = {
            ID_ESFERA_INSTRUCCION: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            ABREVIATURA: $("#ABREVIATURA").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            FLG_RESULT: $('#FLG_RESULT').val(),
            XID_ESFERA_INSTRUCCION: $("#XID_ESFERA_INSTRUCCION").val().trim()
        }
         

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/EsferaInstruccion/SaveEsferaInstruccion',
            type: 'POST',
            data: JSON.stringify({ objRegistro: T_MAE_ESFERA_INSTRUCCION }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                } else {

                    
                    if (data.flag == "true") {
                        $("#contenedor").modal('hide');
                        $('#gridRegistro').data('kendoGrid').dataSource.read();
                        $('#gridRegistro').data('kendoGrid').refresh();
                    } else {
                        $("#contenedor2").modal('hide');
                    }
                    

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