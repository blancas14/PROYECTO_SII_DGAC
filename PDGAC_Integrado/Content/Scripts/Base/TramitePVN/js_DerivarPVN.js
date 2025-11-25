$(document).ready(function () {

    var maxLength = 250;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#charsObsPVN').text(length + ' caracteres restantes');
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;
    var cont_checkbox = 0;

    if ($("#OBSERVACION").val().trim() == "") {
        flg = false;
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una Observación" }] })
    }
    $('input:checkbox.chbx_AREA_EVALUACION_AUT').each(function () {
        if (this.checked)
            cont_checkbox++;  
    });
    if (cont_checkbox == 0)
    {
        flg = false;
        objData.push({ "": [{ ErrorMessage: "Debe seleccionar por lo menos un área colaboradora" }] })
    }

    if (flg) {
        $("#divErrorDeriva").hide();
    }
    else {
        $("#divErrorDeriva").html('<strong>No se puede derivar</strong><ul id="ulListaErrorDeriva"></ul>');
        errorAddJS("divErrorDeriva", "ulListaErrorDeriva", objData)
    }

    return flg;
}

$("#btnSendDerivacion").bind("click", function () {

    if (validDatos()) {

            bootbox.confirm("¿Estas seguro de realizar la derivación: ?", function (result) {
            if (result) {

                var T_GENM_DERIVACION_PERMISO_AUT = {
                    ID_DERIVACION_PERMISO_AUT: 0,
                    OBSERVACION: $("#OBSERVACION").val().trim(),
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_PERMISO_VUELO: $("#XID_PERMISO_VUELO").val().trim()

                }

                console.log(T_GENM_DERIVACION_PERMISO_AUT);

                var L_Area = [];
                $('input:checkbox.chbx_AREA_EVALUACION_AUT').each(function () {
                    if (this.checked)
                    {
                        var Area = {
                            XID_AREA_EVALUACION_AUT: $(this).val()
                        };
                        L_Area.push(Area);
                    }
                });

                console.log(L_Area);

                
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/TramitePVN/SaveDerivacionPVN',
                    type: 'POST',
                    data: JSON.stringify({
                        objDerivacion: T_GENM_DERIVACION_PERMISO_AUT,
                        L_Area: L_Area
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorDeriva", "ulListaErrorDeriva", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            window.location.reload();
                            //$(location).attr("href", data.url);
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

        
    }

    

});