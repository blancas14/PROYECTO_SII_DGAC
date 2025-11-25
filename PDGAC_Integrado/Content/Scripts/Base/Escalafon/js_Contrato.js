$(function (e) {

    $("#treeview").kendoTreeView({
        select: function (e) {
            debugger;

            $("#divConsultaContrato").removeAttr("style");
            $("#divRegistroContrato").removeAttr("style");

            $("#divRegistroContrato").attr("style", "display:none;");

            $("#DIV_FORMULARIO").removeClass("animated");
            $("#DIV_FORMULARIO").removeClass("fadeIn");

            //console.log(e);
            //console.log("Selecting", e.node);
            var _element = e.node; 
            var _contrato = $(_element).attr("data-contrato");
            if (_contrato != null && $.trim(_contrato).length > 0)
            {
                //alert(_contrato);
                $("#XID_CONTRATO_TRABAJADOR").val(_contrato);
                $("#btnSearchContrato").click();
            }
                
        }
    });

    


    if (getUrlParameter('success') == '1') {
        //addKendoMessage("success", "successTemplate", "SII-DGAC", "Se procesaron sus cambios exitosamente");
    }

    $("#tabs a").on("click", function (e) {
        e.preventDefault();
        var url = $(this).attr('data-url');
        $(location).attr("href", url);

    });

    $("#DIV_FORMULARIO").find(".k-ComboBox").css("width", "100%").kendoComboBox({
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


    $("#DIV_FORMULARIO").find("#FEC_AFILIACION_AFP").kendoDatePicker();


    $("#DIV_FORMULARIO").find("#FEC_CONTRATO").kendoDatePicker({
        change: onChangeInicio
    });

    $("#DIV_FORMULARIO").find("#FEC_RESOLUCION").kendoDatePicker();

    $("#DIV_FORMULARIO").find("#FEC_FIN").kendoDatePicker();

    $("#DIV_FORMULARIO").find("#XID_CONDICION_LABORAL").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCondicionLaboral();
            }
        });

    });

    //Change CondicionLaboral
    function ChangeCondicionLaboral() {
        CargarTipoContrato($("#DIV_FORMULARIO").find("#XID_CONDICION_LABORAL").val());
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

                $("#DIV_FORMULARIO").find("#XID_TIPO_CONTRATO").find('option').remove();
                $("#DIV_FORMULARIO").find('#XID_TIPO_CONTRATO').append($('<option>', {
                    value: '',
                    text: '[SELECCIONE]'
                }));
                $.each(data, function (index, value) {
                    $("#DIV_FORMULARIO").find('#XID_TIPO_CONTRATO').append($('<option>', {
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

    $("#DIV_FORMULARIO").find("#CANT_DIAS_VACACION").autoNumeric('init', { vMin: 0, vMax: 30, aSep: '' });

    $("#DIV_FORMULARIO").find("#XID_SEDE_CON").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeDireccionMTC($("#DIV_FORMULARIO").find("#XID_SEDE_CON").attr("data-cbx"), $("#DIV_FORMULARIO").find("#XID_SEDE_CON").val());
            }
        });

    });

    $("#DIV_FORMULARIO").find("#XID_SEDE_RRHH").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeDireccionMTC($("#DIV_FORMULARIO").find("#XID_SEDE_RRHH").attr("data-cbx"), $("#DIV_FORMULARIO").find("#XID_SEDE_RRHH").val());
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

                $("#DIV_FORMULARIO").find("#" + condition + "_XID_DIRECCION_MTC").find('option').remove();
                $("#DIV_FORMULARIO").find("#" + condition + "_XID_DIRECCION_MTC").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $("#DIV_FORMULARIO").find("#" + condition + "_XID_COORDINACION_TECNICA").find('option').remove();
                $("#DIV_FORMULARIO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $.each(data, function (index, value) {
                    $("#DIV_FORMULARIO").find("#" + condition + "_XID_DIRECCION_MTC").append($('<option>', {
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


    $("#DIV_FORMULARIO").find("#CBX_CON_XID_DIRECCION_MTC").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCoordinacion($("#DIV_FORMULARIO").find("#CBX_CON_XID_DIRECCION_MTC").attr("data-cbx"), $("#DIV_FORMULARIO").find("#CBX_CON_XID_DIRECCION_MTC").val());
            }
        });

    });

    $("#DIV_FORMULARIO").find("#CBX_RRHH_XID_DIRECCION_MTC").change(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/TramiteOnline/TestConnection",
            success: function (data) {
                ChangeCoordinacion($("#DIV_FORMULARIO").find("#CBX_RRHH_XID_DIRECCION_MTC").attr("data-cbx"), $("#DIV_FORMULARIO").find("#CBX_RRHH_XID_DIRECCION_MTC").val());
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

                $("#DIV_FORMULARIO").find("#" + condition + "_XID_COORDINACION_TECNICA").find('option').remove();
                $("#DIV_FORMULARIO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
                    value: '',
                    text: '-SELECCIONE-'
                }));

                $.each(data, function (index, value) {
                    $("#DIV_FORMULARIO").find("#" + condition + "_XID_COORDINACION_TECNICA").append($('<option>', {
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

        var _Inicio = $("#DIV_FORMULARIO").find("#FEC_CONTRATO").data("kendoDatePicker").value();

        $("#DIV_FORMULARIO").find("#FEC_FIN").val('');

        if (_Inicio != null) {

            $("#DIV_FORMULARIO").find("#FEC_FIN").css("max-width", "130px;").kendoDatePicker({
                format: "dd/MM/yyyy",
                min: _Inicio
            });
        }
        else {
            $("#DIV_FORMULARIO").find("#FEC_FIN").css("max-width", "130px;").kendoDatePicker();
        }
        $("#DIV_FORMULARIO").find(".k-datepicker").removeAttr('style').css("max-width", "130px;");

    }

    $("#DIV_FORMULARIO").find('#FLG_BANCO_SUELDO').bootstrapToggle({
        on: 'DEPÓSITO',
        off: 'CHEQUE'
    });

    $("#DIV_FORMULARIO").find('#FLG_BANCO_AFP').bootstrapToggle({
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
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });


    $("#DIV_FORMULARIO").submit(function (e) {
        $(".valError").removeClass("valError");
        var formData = new FormData(document.getElementById("DIV_FORMULARIO"));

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
                    errorAddModelo("divErrorContrato", "ulListaErrorContrato", data.errores);
                    bootbox.alert("<div class='row'><div class='col-md-12'><strong>SII-DGAC</strong><hr>" + $("#div_errorContrato").html() + "</div></div>");
                } else {
                    $(location).attr("href", data.url);
                }
                desbloqObject();
            }
        });
    });


    

});

$('body').on("click", "#btnAddContrato", function () {
    debugger;
    $("#divConsultaContrato").removeAttr("style");
    $("#divRegistroContrato").removeAttr("style");

    $("#divConsultaContrato").attr("style", "display:none;");

    $("#DIV_FORMULARIO").addClass("animated");
    $("#DIV_FORMULARIO").addClass("fadeIn");

    var treeView = $("#treeview").data("kendoTreeView");
    treeView.select($());
});


$('body').on("click", "#btnSearchContrato", function () {
    //alert($("#XID_CONTRATO_TRABAJADOR").val());

    $("#div_DetalleContrato").html("<span class='fa fa-spinner fa-pulse fa-3x fa-fw'></span><h4>PROCESANDO SU CONSULTA</h4>");

});


$('.contenedorReporte').on('hidden.bs.modal', function () {
    location.reload();
})

function validaSearchContrato() {

    $("#div_DetalleContrato").html("");

    var valido = $("#XID_CONTRATO_TRABAJADOR").val() && $("#XID_CONTRATO_TRABAJADOR").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Seleccione un contrato");
        $.unblockUI();
        js_exit();
    }

    return valido;
}


function isTrue(obj) {
    if (obj == "") {
        return false;
    } else if (obj == null) {
        return false;
    } else if (obj == 0) {
        return false;
    } else if (obj === false) {
        return false;
    } else {
        return true;
    }
}