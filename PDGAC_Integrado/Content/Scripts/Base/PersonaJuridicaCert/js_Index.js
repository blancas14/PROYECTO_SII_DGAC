$(document).ready(function () {

    LoadPErsonaJuridica();

    $(window).load(function () {
        //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
        $('#txtRazonSocial').typeahead({
            minLength: 3,
            source: function (query, process) {
                return $.getJSON(
                    '/PersonaJuridica/ListaPersonaJuridica',
                    { filtro: query },
                    function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);

                    });
            },
            displayText: function (item) { return item.label; },
            afterSelect: function (item) {
                LoadPErsonaJuridica();
            }
        });

    });


    shortcut.add("alt+i", function () { $("#txtRazonSocial").focus(); });

    shortcut.add("alt+b", function () { EventSearch(); });
    $("#btnSearch").click(function () { EventSearch(); });

    shortcut.add("alt+l", function () { EventClean(); });
    $("#btnClean").click(function () { EventClean(); });

    shortcut.add("alt+n", function () { EventNew('BtnaddNewJuridica'); });
    $("#BtnaddNewJuridica").click(function () { EventNew('BtnaddNewJuridica'); });

    shortcut.add("alt+c", function () { EventAddContactos('BtnaddContacts'); });
    $("#BtnaddContacts").click(function () { EventAddContactos('BtnaddContacts'); });

    shortcut.add("alt+a", function () { EventAdAutorizacioness('BtnaddAutorizaciones'); });
    $("#BtnaddAutorizaciones").click(function () { EventAdAutorizacioness('BtnaddAutorizaciones'); });

    shortcut.add("alt+e", function () { EventAdCertificaciones('BtnViewCertificaciones'); });
    $("#BtnViewCertificaciones").click(function () { EventAdCertificaciones('BtnViewCertificaciones'); });

    shortcut.add("alt+d", function () { EventViewDetalle('BtnViewDetalleEmpresa'); });
    $("#BtnViewDetalleEmpresa").click(function () { EventViewDetalle('BtnViewDetalleEmpresa'); });


    $('#txtRazonSocial').keypress(function (e) {
        if (e.keyCode == 13) {
            LoadPErsonaJuridica();
        }
    });

    $('#txtfiltroruc').keypress(function (e) {
        if (e.keyCode == 13) {
            LoadPErsonaJuridica();
        }
    });

});

function EventSearch() {
    LoadPErsonaJuridica();
}

function EventClean() {
    $("#txtRazonSocial").val("");
    $("#txtfiltroruc").val("");
    LoadPErsonaJuridica();
    $("#txtRazonSocial").focus();
}

function EventNew(BtnaddNewJuridica) {

    var url = $("#" + BtnaddNewJuridica).attr('data-url');
    console.log(url);

    $(location).attr("href", url);

}

function EventAddContactos(BtnaddContacts) {

    var dataDetalleEmpresa = $("#gridPErsonaJuridicaCert").data("kendoGrid");
    var itemDataEmpresa = dataDetalleEmpresa.dataItem(dataDetalleEmpresa.select());
    if (itemDataEmpresa != undefined) {
        var url = $("#" + BtnaddContacts).attr('data-url') + '&XPERSONAJURIDICA=' + itemDataEmpresa.XPERSONAJURIDICA;
        $(location).attr("href", url);
    }
    else {
        bootbox.alert("Seleccione una Empresa");
    }

}

function EventAdAutorizacioness(BtnaddAutorizaciones) {
    var dataDetalleEmpresa = $("#gridPErsonaJuridicaCert").data("kendoGrid");
    var itemDataEmpresa = dataDetalleEmpresa.dataItem(dataDetalleEmpresa.select());
    if (itemDataEmpresa != undefined) {
        var url = $("#" + BtnaddAutorizaciones).attr('data-url') + '&XPERSONAJURIDICA=' + itemDataEmpresa.XPERSONAJURIDICA;
        $(location).attr("href", url);
    }
    else {
        bootbox.alert("Seleccione una Empresa");
    }
}

function EventAdCertificaciones(BtnViewCertificaciones) {
    var dataDetalleEmpresa = $("#gridPErsonaJuridicaCert").data("kendoGrid");
    var itemDataEmpresa = dataDetalleEmpresa.dataItem(dataDetalleEmpresa.select());
    if (itemDataEmpresa != undefined) {
        var url = $("#" + BtnViewCertificaciones).attr('data-url') + '&XPERSONAJURIDICA=' + itemDataEmpresa.XPERSONAJURIDICA;
        $(location).attr("href", url);
    }
    else {
        bootbox.alert("Seleccione una Empresa");
    }
}

function EventViewDetalle(BtnViewDetalleEmpresa) {
    var dataDetalleEmpresa = $("#gridPErsonaJuridicaCert").data("kendoGrid");
    var itemDataEmpresa = dataDetalleEmpresa.dataItem(dataDetalleEmpresa.select());
    if (itemDataEmpresa != undefined) {
        var url = $("#" + BtnViewDetalleEmpresa).attr('data-url') + '&IDPERSONAJURIDICA=' + itemDataEmpresa.XPERSONAJURIDICA;
        $(location).attr("href", url);
    }
    else {
        bootbox.alert("Seleccione una Empresa");
    }
}

function LoadPErsonaJuridica() {

    $("#gridPErsonaJuridicaCert").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridicaCert/ListaPersonaJuridica",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objRazon: $('#txtRazonSocial').val(), objRuc: $('#txtfiltroruc').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_MAE_PERSONA_JURUDUCA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XPERSONAJURIDICA: { type: "string" },
                    XTIPO_USUARIO: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    RUC: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 15,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridPErsonaJuridicaCert").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "single",
        //height: 400,
        columns: [
            {
                field: "XPERSONAJURIDICA",
                title: "ID_PERSDONA_JURIDICA",
                hidden: true
            }, {
                field: "XTIPO_USUARIO",
                title: "ID_TIPO_USUARIO",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "<div align='center'><strong>RAZON SOCIAL</strong></div>",
                width: 350
            }, {
                field: "RUC",
                title: "<div align='center'><strong>RUC</strong></div>",
                width: 200
            }, {
                field: "FLG_ESTADO",
                title: "<div align='center'><strong>ACTIVO?</strong></div>",
                //template: "# if (FLG_ESTADO == true) {# <div aling='center'><span class='badge badge-success'>Activa</span>  <input type='checkbox' checked='checked' disabled='disabled'/></div> # } else {# <div aling='center'><input type='checkbox' disabled='disabled'/></div> #} #",
                template: "# if (FLG_ESTADO == true) {# <div align='center'><span class='badge badge-success'>Activa</span></div> # } else {# <div align='center'><span class='badge badge-secundary'>Inactiva</span></div> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}