$(document).ready(function () {
    $(window).load(function () {
        cargarGridContacto();
    });

    $("#btnBuscarContacto").click(function () {
        cargarGridContacto();
    });

    $("#addModifyContacto").click(function () {
        var dataDetalleContacto = $("#gridContactos").data("kendoGrid");
        var itemDataContacto = dataDetalleContacto.dataItem(dataDetalleContacto.select());

        if (itemDataContacto != undefined) {
            var url = $(this).attr('data-url') + '?Contacto=' + itemDataContacto.XCONTACTO;
            console.log(url);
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
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $('#txtfiltroNom').keypress(function (e) {
        if (e.keyCode == 13) {
            cargarGridContacto();
        }
    });

    $('#txtfiltroApe').keypress(function (e) {
        if (e.keyCode == 13) {
            cargarGridContacto();
        }
    });

    /*INICIO*/
    var waitingDialog = waitingDialog || (function ($) {
        'use strict';
        // Creating modal dialog's DOM
        var $dialog = $(
            '<div class="modal fade" data-backdrop="static" data-keyboard="false" tabindex="-1" role="dialog" aria-hidden="true" style="padding-top:15%; overflow-y:visible;">' +
            '<div class="modal-dialog modal-m">' +
            '<div class="modal-content">' +
            '<div class="modal-header"><h3 style="margin:0;"></h3></div>' +
            '<div class="modal-body">' +
            '<div class="progress progress-striped active" style="margin-bottom:0;"><div class="progress-bar" style="width: 100%"></div></div>' +
            '</div>' +
            '</div></div></div>');

        return {
            /**
             * Opens our dialog
             * @param message Custom message
             * @param options Custom options:
             * 				  options.dialogSize - bootstrap postfix for dialog size, e.g. "sm", "m";
             * 				  options.progressType - bootstrap postfix for progress bar type, e.g. "success", "warning".
             */
            show: function (message, options) {
                // Assigning defaults
                if (typeof options === 'undefined') {
                    options = {};
                }
                if (typeof message === 'undefined') {
                    message = 'Loading';
                }
                var settings = $.extend({
                    dialogSize: 'm',
                    progressType: '',
                    onHide: null // This callback runs after the dialog was hidden
                }, options);

                // Configuring dialog
                $dialog.find('.modal-dialog').attr('class', 'modal-dialog').addClass('modal-' + settings.dialogSize);
                $dialog.find('.progress-bar').attr('class', 'progress-bar');
                if (settings.progressType) {
                    $dialog.find('.progress-bar').addClass('progress-bar-' + settings.progressType);
                }
                $dialog.find('h3').text(message);
                // Adding callbacks
                if (typeof settings.onHide === 'function') {
                    $dialog.off('hidden.bs.modal').on('hidden.bs.modal', function (e) {
                        settings.onHide.call($dialog);
                    });
                }
                // Opening dialog
                $dialog.modal();
            },
            //Closes dialog
            hide: function () {
                $dialog.modal('hide');
            }
        };
    })(jQuery);

    /*FIN*/
    $("#BtnAddInformationHistory").click(function () {
        bootbox.confirm("¿Esta Seguro de almacenar la nueva Información Proporcionada?", function (result) {
            if (result) {
                var url = $("#BtnAddInformationHistory").attr('data-url');
                console.log(url);

                if (ValidaSavePersonaJuridica()) {
                    var oPERSONAJURIDICA = {
                        ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
                        XPERSONAJURIDICA: $("#XPERSONAJURIDICA").val(),
                        FLG_RUC: $('#FLG_RUC').is(':checked') == true ? true : false, //
                        RUC: $("#RUC").val(),
                        RAZON_SOCIAL: $("#RAZON_SOCIAL").val(),
                        NOMBRE_COMERCIAL: $("#NOMBRE_COMERCIAL").val(),
                        TIPO_CONTRIBUYENTE: $("#TIPO_CONTRIBUYENTE").val(), //
                        ACTIVIDAD_ECONIMICA: $("#ACTIVIDAD_ECONIMICA").val(), //
                        DESC_ESTADO: $("#DESC_ESTADO").val(),   //
                        DESC_CONDICION: $("#DESC_CONDICION").val(),
                        FLG_NACIONALIDAD: $('#XFLG_NACIONALIDAD').val() == "1" ? true : false,
                        XPAIS_ORIGEN: $('#XFLG_NACIONALIDAD').val() == "0" ? $("#XPAIS_ORIGEN").val() : null,
                        XDEPARTAMENTO: $('#FLG_RUC').is(':checked') == true ? null : $("#XDEPARTAMENTO").val(),
                        XPROVINCIA: $('#FLG_RUC').is(':checked') == true ? null : $("#XPROVINCIA").val(),
                        XDISTRITO: $('#FLG_RUC').is(':checked') == true ? null : $("#XDISTRITO").val(),
                        DESC_DEPARTAMENTO: $("#DESC_DEPARTAMENTO").val(),
                        DESC_PROVINCIA: $("#DESC_PROVINCIA").val(),
                        DESC_DISTRITO: $("#DESC_DISTRITO").val(),
                        DIRECCION: $("#DIRECCIONPJ").val(),
                        DIRECCION_ALTERNATIVA: $("#DIRECCION_ALTERNATIVA").val(),
                        //XPAIS: $("#XPAIS").val(),
                        TELEFONO1: $("#TELEFONO1").val(),
                        TELEFONO2: $("#TELEFONO2").val(),
                        EMAIL: $("#EMAIL").val(),
                        PAGINA_WEB: $("#PAGINA_WEB").val(),
                        CODIGO_OACI: $("#CODIGO_OACI").val(),
                        FLG_DEPENDENCIA: $('#FLG_DEPENDENCIA').is(':checked') == true ? true : false, //
                        XPERSONAJURIDICA_DEPEN: $("#XPERSONAJURIDICA_DEPEN").val(),  //
                        FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                        ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                        FEC_REG: $("#FEC_REG").val(),
                        ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                        FEC_ACT: $("#FEC_ACT").val()
                    };
                    console.log(oPERSONAJURIDICA);

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ oPERSONAJURIDICA: oPERSONAJURIDICA }),
                        beforeSend: function () {
                            waitingDialog.show('Almacenando Información');
                            setTimeout(function () { waitingDialog.hide(); }, 2000);
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorPersonaJuridica", "ulListaErrorPersonaJuridica", data.errores);
                            } else {
                                setInterval(function () {
                                    $(location).attr("href", "/PersonaJuridicaCert");
                                }, 2000);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });

                    /*
                    $.ajax({
                        url: url,
                        beforeSend: function () {
                            waitingDialog.show('Almacenando Información');
                            setTimeout(function () { waitingDialog.hide(); }, 2000);
                        },
                        success: function (data) {

                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorPersonaJuridica", "ulListaErrorPersonaJuridica", data.errores);
                            }
                            else {
                                setInterval(function () {
                                    $(location).attr("href", "/PersonaJuridicaCert");
                                }, 2000);
                            }
                        }
                    });*/
                }
            }
        });
    });
});

function ValidaSavePersonaJuridica() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#FLG_RUC').is(':checked')) {
        if ($("#RUC").val().trim() == "") {
            flg = false;
            objData.push({ "RUC": [{ ErrorMessage: "Debe ingresar el RUC" }] })
        }
        if ($("#RUC").val().trim().length != 11) {
            flg = false;
            objData.push({ "RUC": [{ ErrorMessage: "El RUC debe contener 11 digitos" }] })
        }
        if ($("#RAZON_SOCIAL").val().trim() == "") {
            flg = false;
            objData.push({ "RAZON_SOCIAL": [{ ErrorMessage: "La empresa Debe Contar con una Razon Social" }] })
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "0") {
            if ($("#XPAIS_ORIGEN").data("kendoComboBox").value() == null || $("#XPAIS_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPAIS_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPAIS_ORIGEN": [{ ErrorMessage: "Debe Seleccionar el Pais de Origen" }] })
            }
        }
        if ($("#TELEFONO1").val().trim() == "" && $("#TELEFONO2").val().trim() == "") {
            flg = false;
            objData.push({ "TELEFONO1": [{ ErrorMessage: "Debe Ingresar almenos un teléfono" }] })
        }
    }
    else {
        if ($("#RAZON_SOCIAL").val().trim() == "") {
            flg = false;
            objData.push({ "RAZON_SOCIAL": [{ ErrorMessage: "La empresa Debe Contar con una Razon Social" }] })
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "0") {
            if ($("#XPAIS_ORIGEN").data("kendoComboBox").value() == null || $("#XPAIS_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPAIS_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPAIS_ORIGEN": [{ ErrorMessage: "Debe Seleccionar el Pais de Origen" }] })
            }
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "1") {
            if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe Seleccionar un Departamento" }] })
            }
            if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe Seleccionar una Provincia" }] })
            }
            if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe Seleccionar un Distrito" }] })
            }
        }
        if ($("#TELEFONO1").val().trim() == "" && $("#TELEFONO2").val().trim() == "") {
            flg = false;
            objData.push({ "TELEFONO1": [{ ErrorMessage: "Debe Ingresar almenos un teléfono" }] })
        }
        if ($('#FLG_DEPENDENCIA').is(':checked')) {
            if ($("#XPERSONAJURIDICA_DEPEN").val().trim() == "") {
                flg = false;
                objData.push({ "RAZON_SOCIAL_DEPEN": [{ ErrorMessage: "Debe Asignar una Empresa" }] })
            }
        }
    }
    if (flg) {
        $("#divErrorPersonaJuridica").hide();
    }
    else {
        $("#divErrorPersonaJuridica").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPersonaJuridica"></ul>');
        errorAddJS("divErrorPersonaJuridica", "ulListaErrorPersonaJuridica", objData)
    }
    return flg;
}

function cargarGridContacto() {
    $("#gridContactos").html('');
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridica/ListarContacto",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
                    filtro_Nombre: $('#txtfiltroNom').val(),
                    filtro_Apellidos: $('#txtfiltroApe').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "L_GENM_CONTACTO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCONTACTO: { type: "string" },
                    XPERSONA_NATURAL: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDOS: { type: "string" },
                    CORREO: { type: "string" },
                    CARGO_DESCRIPCION: { type: "string" },
                    DIRECCION: { type: "string" },
                    TELEFONO: { type: "string" },
                    TELEFONO_ADICIONAL: { type: "string" }
                    //FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridContactos").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XCONTACTO",
                title: "ID_CONTACTO",
                hidden: true
            }, {
                field: "XPERSONA_NATURAL",
                title: "ID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "NOMBRES",
                title: "<div align=center><strong>NOMBRES</strong></div>",
                width: 150
            }, {
                field: "APELLIDOS",
                title: "<div align=center><strong>APELLIDOS</strong></div>",
                width: 150
            }, {
                field: "CARGO_DESCRIPCION",
                title: "<div align=center><strong>CARGO</strong></div>",
                width: 120
            }, {
                field: "DIRECCION",
                title: "<div align=center><strong>DIRECCION</strong></div>",
                width: 250
            }, {
                field: "CORREO",
                title: "<div align=center><strong>CORREO</strong></div>",
                width: 200
            }, {
                field: "TELEFONO",
                title: "<div align=center><strong>TELEFONO</strong></div>",
                width: 100
            }, {
                field: "TELEFONO_ADICIONAL",
                title: "<div align=center><strong>TELEFONO <BR>ADICIONAL</strong></div>",
                width: 100
            }]
    }).data("kendoGrid");
}