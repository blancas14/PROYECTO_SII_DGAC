$(function (e) {

    if (getUrlParameter('success') == '1') {
        //addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
    }

    $("#tabs a").on("click", function (e) {
        e.preventDefault();
        var url = $(this).attr('data-url');
        $(location).attr("href", url);
    });

    $("#UPDATE_CONTRATO").find(".k-ComboBox").css("width", "100%").kendoComboBox({
        placeholder: "-SELECCIONE-",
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


    $("#UPDATE_CONTRATO").find("#FEC_AFILIACION_AFP").kendoDatePicker();


    $("#UPDATE_CONTRATO").find("#FEC_CONTRATO").kendoDatePicker({
        change: onChangeInicio
    });

    $("#UPDATE_CONTRATO").find("#FEC_RESOLUCION").kendoDatePicker();

    $("#UPDATE_CONTRATO").find("#FEC_FIN").kendoDatePicker();

    $("#UPDATE_CONTRATO").find("#XID_CONDICION_LABORAL").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCondicionLaboral();
            }
        });
        
    });
    
    $("#CANT_DIAS_VACACION").autoNumeric('init', { vMin: 0, vMax: 30, aSep: '' });

    //Change CondicionLaboral
    function ChangeCondicionLaboral() {
        CargarTipoContrato($("#UPDATE_CONTRATO").find("#XID_CONDICION_LABORAL").val());
    }

    //Cargar Datos CondicionLaboral
    function CargarTipoContrato(condicion) {

        var data;
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Escalafon/CargarTipoContrato',
            type: 'POST',
            data: JSON.stringify({ XID_CONDICION_LABORAL: condicion }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (JsonResponse) {

                data = JsonResponse.l_T_MAE_TIPO_CONTRATO;

                $("#UPDATE_CONTRATO").find("#XID_TIPO_CONTRATO").find('option').remove();
                $("#UPDATE_CONTRATO").find('#XID_TIPO_CONTRATO').append($('<option>', {
                    value: '',
                    text: '[SELECCIONE]'
                }));
                $.each(data, function (index, value) {
                    $("#UPDATE_CONTRATO").find('#XID_TIPO_CONTRATO').append($('<option>', {
                        value: value.XID_TIPO_CONTRATO,
                        text: value.DESCRIPCION
                    }));
                });

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
    }


    $("#UPDATE_CONTRATO").find("#XID_SEDE_CON").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeDireccionMTC($("#UPDATE_CONTRATO").find("#XID_SEDE_CON").attr("data-cbx"), $("#UPDATE_CONTRATO").find("#XID_SEDE_CON").val());
            }
        });

    });

    $("#UPDATE_CONTRATO").find("#XID_SEDE_RRHH").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeDireccionMTC($("#UPDATE_CONTRATO").find("#XID_SEDE_RRHH").attr("data-cbx"), $("#UPDATE_CONTRATO").find("#XID_SEDE_RRHH").val());
            }
        });

    });

    function ChangeDireccionMTC(condition, value) {
        var data;
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Escalafon/CargarDireccionMTC',
            type: 'POST',
            data: JSON.stringify({ XID_SEDE: value }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (JsonResponse) {

                data = JsonResponse.l_T_GENM_DIRECCION_MTC;

                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_DIRECCION_MTC").find('option').remove();
                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_DIRECCION_MTC").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_COORDINACION_TECNICA").find('option').remove();
                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $.each(data, function (index, value) {
                    $("#UPDATE_CONTRATO").find("#" + condition + "_XID_DIRECCION_MTC").append($('<option>', {
                        value: value.XID_DIRECCION_MTC,
                        text: value.DESCRIPCION
                    }));
                });

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
    }


    $("#UPDATE_CONTRATO").find("#CBX_CON_XID_DIRECCION_MTC").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCoordinacion($("#UPDATE_CONTRATO").find("#CBX_CON_XID_DIRECCION_MTC").attr("data-cbx"), $("#UPDATE_CONTRATO").find("#CBX_CON_XID_DIRECCION_MTC").val());
            }
        });

    });

    $("#UPDATE_CONTRATO").find("#CBX_RRHH_XID_DIRECCION_MTC").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCoordinacion($("#UPDATE_CONTRATO").find("#CBX_RRHH_XID_DIRECCION_MTC").attr("data-cbx"), $("#UPDATE_CONTRATO").find("#CBX_RRHH_XID_DIRECCION_MTC").val());
            }
        });

    });

    function ChangeCoordinacion(condition, value) {
        debugger;
        var data;
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Escalafon/CargarCoordinacionTecnica',
            type: 'POST',
            data: JSON.stringify({ XID_DIRECCION: value }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (JsonResponse) {

                data = JsonResponse.l_T_GENM_COORDINACION_TECNICA;

                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_COORDINACION_TECNICA").find('option').remove();
                $("#UPDATE_CONTRATO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $.each(data, function (index, value) {
                    $("#UPDATE_CONTRATO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
                        value: value.XID_COORDINACION_TECNICA,
                        text: value.DESCRIPCION
                    }));
                });

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
    }


    function onChangeInicio() {

        var _Inicio = $("#UPDATE_CONTRATO").find("#FEC_CONTRATO").data("kendoDatePicker").value();

        $("#UPDATE_CONTRATO").find("#FEC_FIN").val('');

        if (_Inicio != null) {

            $("#UPDATE_CONTRATO").find("#FEC_FIN").css("max-width", "130px;").kendoDatePicker({
                format: "dd/MM/yyyy",
                min: _Inicio
            });
        }
        else {
            $("#UPDATE_CONTRATO").find("#FEC_FIN").css("max-width", "130px;").kendoDatePicker();
        }
        $("#UPDATE_CONTRATO").find(".k-datepicker").removeAttr('style').css("max-width", "130px;");

    }
    
    $("#UPDATE_CONTRATO").find('#FLG_BANCO_SUELDO').bootstrapToggle({
        on: 'DEPÓSITO',
        off: 'CHEQUE'
    });

    $("#UPDATE_CONTRATO").find('#FLG_BANCO_AFP').bootstrapToggle({
        on: 'DEPÓSITO',
        off: 'CHEQUE'
    });


    function getUrlParameter(name) {
        var url = window.location.href;
        name = name.replace(/[\[\]]/g, "\\$&");
        var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
            results = regex.exec(url);
        if (!results) return null;
        if (!results[2]) return '';
        return decodeURIComponent(results[2].replace(/\+/g, " "));
    }

    $("#btnWorkHistory").click(function () {

        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModalReporte";
        var seccionContenedor = ".contenedorReporte";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();

                $("#div_Update").html("");

                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });


    $("#UPDATE_CONTRATO").submit(function (e) {
        $(".valError").removeClass("valError");
        var formData = new FormData(document.getElementById("UPDATE_CONTRATO"));

        e.preventDefault();

        $.ajax({
            type: 'POST',
            url: "/Escalafon/SaveDatosLaroles",
            data: formData,
            dataType: "json",
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorLaboral", "ulListaErrorLaboral", data.errores);
                    bootbox.alert("<div class='row'><div class='col-md-12'><strong>SII-DGAC</strong><hr>" + $("#divErrorLaboral").html() + "</div></div>");
                } else {
                    $(location).attr("href", data.url);
                }
                desbloqObject();
            }
        });
    });


});