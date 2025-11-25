$(document).ready(function () {
    $('#btnDerivar').hide();

    $("#l_ID_TAXONOMIA_SUCESO").css("width", "100%").kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_TAXONOMIA_SUCESO",
        placeholder: "[SELECCIONE]",
        itemTemplate: '<div class="categoria-list">' +
            '<h5 class="fw-semibold">#: data.DESCRIPCION.split("|")[0] #</h5>' +
            '<p class="small">#: data.DESCRIPCION.split("|")[1] #</p>' +
            '</div>',
        //tagTemplate: '#: data.DESCRIPCION.split(" |")[0] #',
        filter: "contains",
        maxSelectedItems: 1
    });

    $('#inspectores-container').on('change', '.inspector-checkbox', function () {
        $('.inspector-checkbox').not(this).prop('checked', false);

        if ($('.inspector-checkbox:checked').length > 0) {
            $('#btnDerivar').show();
            $('#btnGuardar').hide();
        } else {
            $('#btnDerivar').hide();
            $('#btnGuardar').show();
        }
    });

    $("#btnDerivar").click(function () {
        derivarSinov();
    });

});

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#OBS_ADICIONAL").val().trim() == "") {
        flg = false;
        objData.push({ "OBS_ADICIONAL": [{ ErrorMessage: "Debe ingresar una observación" }] })
    }
    if ($("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == null || $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_ID_TAXONOMIA_SUCESO_taglist l_ID_TAXONOMIA_SUCESO_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_ID_TAXONOMIA_SUCESO": [{ ErrorMessage: "Debe seleccionar una posible categoría ADREP" }] })
        $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").input.focus();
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

//$("#btnRegistrar").click(function () {
//    if (validDatos()) {

//        var idx = 0;
//        $('input[name*="inspectores"]').each(function () {
//            if ($(this).is(':checked')) {

//                idx = $(this).val();
//                console.log(idx);

//            }
//        });

//        var T_GEND_REGISTRO_SINOV = {
//            XID_SINOV_DGAC: $("#XID_SINOV_DGAC").val(),
//            OBSERVACION: $("#OBSERVACION").val(),
//            FLG_RESPUESTA: $('input[name="FLG_RESPUESTA"]:checked').val() === 'True' ? true : false,
//            ID_USUARIO_F: idx
//        };

//        console.log(T_GEND_REGISTRO_SINOV);

//        $.ajax({
//            datatype: 'json',
//            contentType: "application/json",
//            url: '/Sinov/SaveRegistro',
//            type: 'POST',
//            data: JSON.stringify({ o_Datos: T_GEND_REGISTRO_SINOV }),
//            beforeSend: function () {
//                bloquoteObject();
//            },
//            success: function (data) {
//                console.log(data);
//                if (!data.rpta) {
//                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
//                } else {
//                    bootbox.alert({
//                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
//                        callback: function () {
//                            window.location = "/Sinov/Index";
//                        }
//                    });
//                }
//                desbloqObject();
//            }
//        }).fail(function (jqxhr, textStatus, error) {
//            var err = textStatus + ', ' + error;
//            console.log("Request Failed: " + err);
//            desbloqObject();
//        });

//    }


//});


$("#btnGuardar").click(function () {
    if (validDatos()) {

        var T_GEND_REGISTRO_SINOV = {
            XID_SINOV_DGAC: $("#XID_SINOV_DGAC").val(),
            OBSERVACION: $("#OBS_ADICIONAL").val(),
            ID_TAXONOMIA_SUCESO_l: $("#l_ID_TAXONOMIA_SUCESO").data("kendoMultiSelect").value().join()
        };

        console.log(T_GEND_REGISTRO_SINOV);

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Sinov/SaveRegSinov',
            type: 'POST',
            data: JSON.stringify({ o_Datos: T_GEND_REGISTRO_SINOV }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                } else {
                    bootbox.alert({
                        message: "<b>LA INFORMACIÓN FUE INGRESADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/Sinov/IndexSeguimiento";
                        }
                    });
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


function derivarSinov() {

    bootbox.dialog({
        title: "¿Está seguro de derivar la notificación?",
        message: '<div class="form-group">' +
            '<label class="control-label fuente">Motivo</label>' +
            '<textarea id="DESC_MOTIVO" name="DESC_MOTIVO" class="form-control fuente" style="width:100%; text-transform: none;" autocomplete="off" placeholder="Ingrese una observación." rows="3" maxlength="2500"></textarea>' +
            '</div>',
        buttons: {
            cancel: {
                label: '<i class="fa fa-times"></i> Cancelar',
                className: 'btn-default',
                callback: function () {
                    // Acción en caso de cancelar
                }
            },
            confirm: {
                label: '<i class="fa fa-check"></i> Derivar',
                className: 'btn-primary',
                callback: function () {
                    var descripcion = $('#DESC_MOTIVO').val().trim();

                    var idx = 0;
                    $('input[name*="inspectores"]').each(function () {
                        if ($(this).is(':checked')) {

                            idx = $(this).val();
                            console.log(idx);

                        }
                    });

                    if (!descripcion) {
                        bootbox.alert('Debe ingresar el motivo');
                        return false;
                    }
                    else {


                        var T_GEND_REGISTRO_SINOV = {
                            XID_SINOV_DGAC: $("#XID_SINOV_DGAC").val(),
                            OBSERVACION: descripcion,
                            ID_USUARIO_INSPECTOR: idx
                        };

                        

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/Sinov/SaveDerivacion',
                            type: 'POST',
                            data: JSON.stringify({ o_Datos: T_GEND_REGISTRO_SINOV }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorRegistro", "ulListaErrorRegistro", data.errores);
                                } else {
                                    bootbox.alert({
                                        message: "<b>LA INFORMACIÓN FUE DERIVADA CON ÉXITO</b>",
                                        callback: function () {
                                            window.location = "/Sinov/IndexSeguimiento";
                                        }
                                    });
                                }
                                desbloqObject();
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            console.log("Request Failed: " + err);
                            desbloqObject();
                        });


                    }

                }
            }
        }
    });


}
