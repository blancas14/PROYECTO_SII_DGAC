$(document).ready(function () {
    $("#FECHA_INICIO").css("width", "200px").kendoDatePicker();
    $("#FECHA_INICIO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $('#FLG_ESTADO').bootstrapToggle({
        on: 'Activo',
        off: 'Inactivo'
    });



    $("#btnRegistrar").bind("click", function () {

        if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
            bootbox.alert("Debe ingresar la Fecha de Inicio");
        } else {

            var T_GENM_PROGRAMA_ESPECIALIDAD = {
                XID_MPROGRAMA_ESPECIALIDAD: $("#XID_MPROGRAMA_ESPECIALIDAD").val(),
                XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
                DESCRIPCION: $("#DESCRIPCION").val(),
                CODIGO_PROGRAMA: $("#CODIGO_PROGRAMA").val(),
                OBSERVACION: $("#OBSERVACION").val(),
                FECHA_INICIO: $("#FECHA_INICIO").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
            }

            if ($.trim($("#XID_MPROGRAMA_ESPECIALIDAD").val()).length == 0) {
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/DireccionCoordinacion/SavePrograma',
                    type: 'POST',
                    data: JSON.stringify({ objPrograma: T_GENM_PROGRAMA_ESPECIALIDAD }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorPrograma", "ulListaErrorPrograma", data.errores);
                        } else {

                            $("#contenedor").modal('hide');
                            CargaDireccionCoordinaciones();
                        }

                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });
            }
            else {
                bootbox.confirm("¿Estas seguro de generar un nuevo programa?", function (result) {
                    if (result) {
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/DireccionCoordinacion/SavePrograma',
                            type: 'POST',
                            data: JSON.stringify({ objPrograma: T_GENM_PROGRAMA_ESPECIALIDAD }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorPrograma", "ulListaErrorPrograma", data.errores);
                                } else {

                                    $("#contenedor").modal('hide');
                                    location.reload();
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
        }


    });


    $("#btnUpdate").bind("click", function () {

        var T_GENM_PROGRAMA_ESPECIALIDAD = {
            XID_MPROGRAMA_ESPECIALIDAD: $("#XID_MPROGRAMA_ESPECIALIDAD").val(),
            XID_DIRECCION_COORDINACION: $("#XID_DIRECCION_COORDINACION").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            CODIGO_PROGRAMA: $("#CODIGO_PROGRAMA").val(),
            OBSERVACION: $("#OBSERVACION").val(),
            FECHA_INICIO: $("#FECHA_INICIO").val(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DireccionCoordinacion/SaveUpdatePrograma',
            type: 'POST',
            data: JSON.stringify({ objPrograma: T_GENM_PROGRAMA_ESPECIALIDAD }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorPrograma", "ulListaErrorPrograma", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    CargaDireccionCoordinaciones();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    });

});

    