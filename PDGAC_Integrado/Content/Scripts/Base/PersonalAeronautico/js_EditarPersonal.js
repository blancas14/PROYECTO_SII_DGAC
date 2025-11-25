function reset() {
    $("#NUMERO_DOCUMENTO").val("");
    $("#APELLIDO_PATERNO").val("");
    $("#APELLIDO_MATERNO").val("");
    $("#NOMBRES").val("");
    $("#CORREO").val("");
    $("#TELEFONO").val("");
    $("#DIRECCION").val("");
    $("#OCUPACION").val("");
    $("#OBSERVACION").val("");
    $("#XFECHA_NACIMIENTO").data("kendoDatePicker").value("");
    $("#XDEPARTAMENTO").data("kendoComboBox").enable(false);
    $("#XPROVINCIA").data("kendoComboBox").enable(false);
    $("#XDISTRITO").data("kendoComboBox").enable(false);
}

$(function () {
    $(".kComboBox").css("width", "100%").kendoComboBox({
        filter: "contains",
        placeholder: "[SELECCIONE]",
        change: function () {
            var combobox = this;
            if (combobox.selectedIndex < 0) {
                combobox.value("");
                return;
            }
        }
    });

    var ID_OLD_TIPO_DOCUMENTO = $("#ID_OLD_TIPO_DOCUMENTO").val();

    if (ID_OLD_TIPO_DOCUMENTO == 5003) {
        $("#ID_TIPO_DOCUMENTO").css("width", "100%").kendoComboBox().data("kendoComboBox").input.attr("readonly", true);
    }

    $("#XFECHA_NACIMIENTO").css("width", "100%").kendoDatePicker();

    $("#PESO").css("width", "100%").kendoNumericTextBox({
        format: "#.0 kg",
        min: 0
    });

    $("#ESTATURA").css("width", "100%").kendoNumericTextBox({
        format: "#.00 m",
        min: 0
    });

    $("#ID_PAIS").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_PAIS",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            if (dataItem.ID_PAIS == 1) {
                $("#XDEPARTAMENTO").data("kendoComboBox").enable();
                $("#XPROVINCIA").data("kendoComboBox").enable();
                $("#XDISTRITO").data("kendoComboBox").enable();
            } else {
                $("#XDEPARTAMENTO").data("kendoComboBox").enable(false);
                $("#XPROVINCIA").data("kendoComboBox").enable(false);
                $("#XDISTRITO").data("kendoComboBox").enable(false);
            }
        }
    });

    $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XDEPARTAMENTO",
        filter: "contains",
        change: function () {
            var options = [{
                XDISTRITO: "",
                DESCRIPCION: "[SELECCIONE]"
            }];
            var select = $("#XDISTRITO").data("kendoComboBox");
            select.setDataSource(options);
            select.value([]);
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/PersonalAeronautico/ListarProvincia",
                data: {
                    XDEPARTAMENTO: dataItem.XDEPARTAMENTO
                },
                success: function (data) {
                    var options = [{
                        XPROVINCIA: "",
                        DESCRIPCION: "[SELECCIONE]"
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XPROVINCIA: item.XPROVINCIA,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });
                    var select = $("#XPROVINCIA").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
    });

    $("#XPROVINCIA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XPROVINCIA",
        filter: "contains",
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/PersonalAeronautico/ListarDistrito",
                data: {
                    XPROVINCIA: dataItem.XPROVINCIA
                },
                success: function (data) {
                    var options = [{
                        XDISTRITO: "",
                        DESCRIPCION: "[SELECCIONE]"
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XDISTRITO: item.XDISTRITO,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XDISTRITO").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
    });

    $("#XDISTRITO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XDISTRITO",
        filter: "contains"
    });

    //$("#RENIEC").click(function () {
    //    $.ajax({
    //        dataType: "json",
    //        url: "/PersonalAeronautico/ServicioReniec",
    //        data: {
    //            NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val()
    //        },
    //        success: function (data) {
    //            if (!data.rpta) {
    //                bootbox.alert("EL SERVICIO CON LA RENIEC NO ESTA LEVANTADO<br> POR FAVOR CONTINUE RELLENANDO LO CAMPOS MANUALMENTE.");
    //                $("#APELLIDO_PATERNO").prop("disabled", false);
    //                $("#APELLIDO_MATERNO").prop("disabled", false);
    //                $("#NOMBRES").prop("disabled", false);
    //                $("#ID_TIPO_GENERO").data("kendoComboBox").enable(true);
    //                $("#ID_TIPO_ESTADO_CIVIL").data("kendoComboBox").enable(true);
    //                $("#XFECHA_NACIMIENTO").data("kendoDatePicker").enable(true);
    //                $("#ID_PAIS").data("kendoComboBox").enable(true);
    //                $("#ID_NACIONALIDAD").data("kendoComboBox").enable(true);
    //                $("#XDEPARTAMENTO").data("kendoComboBox").enable(true);
    //                $("#XPROVINCIA").data("kendoComboBox").enable(true);
    //                $("#XDISTRITO").data("kendoComboBox").enable(true);
    //            } else {
    //                // SI NO HAY ERRO CARGAMOS LA APLICACION
    //            }
    //        }
    //    });
    //});

    
    /*$("#EDITAR_PERSONAL").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/PersonalAeronautico/GuadarPersonal",
            data: $(this).serialize(),
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    location.reload();
                }
            }
        });
    });*/

    $("#EDITAR_PERSONAL").submit(function (e) {

        var formData = new FormData(document.getElementById("EDITAR_PERSONAL"));

        var totalFileFoto = document.getElementById("avatar_foto").files.length;
        var totalFileFirma = document.getElementById("avatar_firma").files.length;

        for (var i = 0; i < totalFileFoto; i++) {
            var file = document.getElementById("avatar_foto").files[i];
            formData.append("Foto_Adjunto", file);
        }

        for (var i = 0; i < totalFileFirma; i++) {
            var file = document.getElementById("avatar_firma").files[i];
            formData.append("Firma_Adjunto", file);
        }

        e.preventDefault();
        $.ajax({
            type: 'POST',
            url: "/PersonalAeronautico/SavePersonal",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {
                    $(location).attr("href", "/PersonalAeronautico/Index");
                }
            }
        });
    });

});