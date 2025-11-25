$(document).ready(function () {
   
    $("#btnRefresh").click(function () {
        bloquoteObject();
        location.reload();
    });
    $('body').on("click", "#btnEmitirLista", function () {
        bootbox.confirm("¿Estas seguro de Iniciar la Lista de Verificación?", function (result) {
            if (result) {
                var _Id_Version = $("#XID_SOLICITUD_RPAS_VERSION").val();
                var _Cont_Sol = $("#XCONT_SOLICITUD").val();
                var _Count_Version = $('#lVersiones option').length;

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaOnlineRPAS/GeneraLista',
                    type: 'POST',
                    data: JSON.stringify({
                        XID_SOLICITUD_RPAS: _Id_Version,
                        XCONT_SOLICITUD: _Cont_Sol,
                        NUM_VERSION: _Count_Version
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                        $("#btnEmitirLista").prop("disabled", true);
                    },
                    success: function (data) {
                        $(".div_Wait").html("");
                        $(".div_Wait").hide();

                        if (!data.rpta) {
                            toastr.error(data.message, 'SII_DGAC');
                            $("#btnEmitirLista").prop("disabled", true);

                        } else {
                            toastr.info(data.message, 'SII_DGAC');
                            $("#btnSelectVersion").click();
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

    $("#lVersiones").css("width", "120px").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else
                PrintReport();
        },
    });

    PrintReport();

    $('body').on("click", ".btnReturn", function () {
        $(location).attr('href', $(this).attr("data-url"));
    });

    $('body').on("click", "#btnAdjuntoRPAS", function () {

        var _solicitud = $("#lVersiones").data("kendoComboBox").value();

        if (_solicitud != undefined) {

            var url = $(this).attr("data-url") + '?XID_SOLICITUD_RPAS=' + _solicitud;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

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

        }
        else {
            bootbox.alert("Se presento inconvenientes al procesar su solicitud");
        }

    });
    


    $('body').on("click", "#btnSaveChangue", function () {

        bootbox.confirm("¿Estas seguro de guardar los cambios?", function (result) {
            if (result) {

                var l_Item = [];
                $("#tblLista").find("tr.trCalifica").each(function () {
                    var _data = $(this).attr("data-input");
                    var oItem = {
                        XID_ITEM_LISTA_EVA_RPAS: _data,
                        FLG_SI: $("input[id='" + "ChbxSi_" + _data + "']").prop('checked'),
                        FLG_NO: $("input[id='" + "ChbxNo_" + _data + "']").prop('checked'),
                        FLG_NA: $("input[id='" + "ChbxNa_" + _data + "']").prop('checked')
                    };

                    l_Item.push(oItem);

                });

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/BandejaOnlineRPAS/SaveChangueCheckList',
                    type: 'POST',
                    data: JSON.stringify({
                        l_Item: l_Item,
                        XID_INFORME_LISTA_EVA_RPAS: $("input[id='XID_INFORME_LISTA_EVA_RPAS_CL']").val()
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);

                        if (!data.rpta) {
                            errorAddJSToast(data.errores);
                        } else {
                            $("#lblNomInspector").html(data.str_nombre);
                            $("#lblFecMod").html(data.str_fecha);
                            toastr.success(data.message, 'SII_DGAC');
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
    });
    
    

});


function PrintReport() {

    $("#XID_SOLICITUD_RPAS_VERSION").val($("#lVersiones").data("kendoComboBox").value());

    $("#div_Informacion").html("<div class='row'><div class='col-md-12'><div class='alert alert-secundary'><i class='fa fa-spinner fa-pulse fa-2x fa-fw'></i> Consultando...</div></div></div>");


    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/BandejaOnlineRPAS/VerHSolicitudRpt',
        type: 'POST',
        data: JSON.stringify({ XID_SOLICITUD_RPAS: $("#lVersiones").data("kendoComboBox").value() }),
        beforeSend: function () {
            bloquoteObject();
            $(".div_Wait").html("<h4 align='center'><strong>Consultando Solicitud...</strong></h3>");
        },
        success: function (data) {
            $(".div_Wait").html("");
            $(".div_Wait").hide();

            if (!data.rpta) {
                $(".div_Wait").show();
                $(".div_Wait").html(data.message);
                desbloqObject();
            } else {

                ViewReportPDF('DivReport', data.beReporte);

                $("#btnSelectVersion").click();

                desbloqObject();
            }

            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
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

function validaSearchForm() {
    $("#div_Informacion").html("");

    var valido = $("#XID_SOLICITUD_RPAS_VERSION").val() && $("#XID_SOLICITUD_RPAS_VERSION").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("No se pudo inicializar el área de trabajo");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function errorAddModeloKendo(divError, listaError, elmContenedor, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $("#" + elmContenedor).find(".k-widget").removeClass("valError");
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + elmContenedor).find("." + key).addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}

