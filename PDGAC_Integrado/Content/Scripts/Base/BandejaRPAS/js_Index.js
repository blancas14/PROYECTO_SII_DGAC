$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    buildGridBandejaRPAS();

    $("#ID_TIPO_PERSONA").css("width", "100%").kendoDropDownList();

    var start = $("#XFECHA_EMISION_DESDE").css("width", "100%").kendoDatePicker({
        change: function () {
            var startDate = start.value();
            var endDate = end.value();

            if (startDate) {
                startDate = new Date(startDate);
                startDate.setDate(startDate.getDate());
                end.min(startDate);
            } else if (endDate) {
                start.max(new Date(endDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var end = $("#XFECHA_EMISION_HASTA").css("width", "100%").kendoDatePicker({
        change: function () {
            var endDate = end.value();
            var startDate = start.value();

            if (endDate) {
                endDate = new Date(endDate);
                endDate.setDate(endDate.getDate());
                start.max(endDate);
            } else if (startDate) {
                end.min(new Date(startDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    start.max(end.value());
    end.min(start.value());

    $("#frmSearchBandejaRPAS").submit(function (e) {
        e.preventDefault();
        buildGridBandejaRPAS();
    });

    $("#frmSearchBandejaRPAS").on("reset", function (e) {
        e.preventDefault();
        $("#P_SOLICITUD").val("");
        $("#XNOMBRE_COMPLETO").val("");
        $("#ID_TIPO_PERSONA").data("kendoDropDownList").value("");
        $("#XFECHA_EMISION_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_EMISION_HASTA").data("kendoDatePicker").value("");
        $("#FLG_ACTIVO").prop("checked", true);
        buildGridBandejaRPAS();
    });

    $("#gridBandejaRPAS").on("click", ".k-grid-envelope", function (e) {
        e.preventDefault();
        var grid = $("#gridBandejaRPAS").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        var message = '<i class="fa fa-exclamation"></i><h2>¿Confirma que desea enviar el certificado de registro de RPAS?</h2><p class="lead text-muted">'
            + dataItem.NOMBRE_COMPLETO
            + '<br/>'
            + dataItem.P_SOLICITUD
            + '</p>';

        bootbox.confirm(message, function (result) {
            if (result) {
                var objData = {
                    XID_REGISTRO_RPAS: dataItem.XID_REGISTRO_RPAS,
                    NUMERO_REGISTRO: dataItem.NUMERO_REGISTRO,
                    CORREO: dataItem.CORREO
                };
                console.log("objData", objData);
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/BandejaRPAS/AjaxSendRegistroRpas",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            console.log(data);
                            bootbox.alert("No se pudo enviar el correo electrónico.");
                        }
                        else {
                            buildGridBandejaRPAS();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });

    $("#gridBandejaRPAS").on("click", ".k-grid-power-off", function (e) {
        e.preventDefault();
        var grid = $("#gridBandejaRPAS").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        var message = '<i class="fa fa-exclamation"></i><h2>¿Confirma que desea inhabilitar el registro de RPAS?</h2><p class="lead text-muted">'
            + dataItem.NOMBRE_COMPLETO
            + '<br/>'
            + dataItem.P_SOLICITUD
            + '</p>';

        bootbox.confirm(message, function (result) {
            if (result) {
                var objData = {
                    XID_REGISTRO_RPAS: dataItem.XID_REGISTRO_RPAS,
                    NUMERO_REGISTRO: dataItem.NUMERO_REGISTRO,
                    CORREO: dataItem.CORREO
                };
                console.log("objData", objData);
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/BandejaRPAS/AjaxDisableRegistroRpas",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            console.log(data);
                            bootbox.alert("No se pudo inhabilitar el registro de RPAS.");
                        }
                        else {
                            buildGridBandejaRPAS();
                        }
                        desbloqObject();
                    }
                });
            }
        });
    });
});

function buildGridBandejaRPAS() {
    $("#gridBandejaRPAS").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/BandejaRPAS/AjaxSearchRegistroRpas"
            },
            parameterMap: function (options, operation) {
                return {
                    P_SOLICITUD: $("#P_SOLICITUD").val(),
                    XNOMBRE_COMPLETO: $("#XNOMBRE_COMPLETO").val(),
                    ID_TIPO_PERSONA: $("#ID_TIPO_PERSONA").val(),
                    XFECHA_EMISION_DESDE: $("#XFECHA_EMISION_DESDE").val(),
                    XFECHA_EMISION_HASTA: $("#XFECHA_EMISION_HASTA").val(),
                    FLG_HISTORICO: $("input[name=FLG_HISTORICO]:checked").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_REGISTRO_RPAS: { type: "string" },
                    NUMERO_REGISTRO: { type: "string" },
                    P_SOLICITUD: { type: "string" },
                    NUMERO_REGISTRO: { type: "string" },
                    NOMBRE_COMPLETO: { type: "string" },
                    XFECHA_SOLICITUD: { type: "string" },
                    XFECHA_EMISION: { type: "string" },
                    CORREO: { type: "string" },
                    DESC_TIPO_PERSONA: { type: "string" },
                    FLG_ENTREGADO: { type: "boolean" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridBandejaRPAS").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        selectable: true,
        columns: [
            {
                field: "XID_REGISTRO_RPAS",
                title: "XID_REGISTRO_RPAS",
                hidden: true
            }, {
                field: "NUMERO_REGISTRO",
                title: "N° DE REGISTRO",
                width: 80
            }, {
                field: "DESC_TIPO_PERSONA",
                title: "TIPO DE PERSONA",
                width: 100
            }, {

                field: "NOMBRE_COMPLETO",
                title: "PROPIETARIO / REPRESENTANTE",
                width: 200
            }, {
                field: "P_SOLICITUD",
                title: "SOLICITUD",
                width: 100
            }, {
                field: "XFECHA_SOLICITUD",
                title: "FECHA SOLICITUD",
                width: 100
            }, {
                field: "XFECHA_EMISION",
                title: "FECHA EMISIÓN",
                width: 100
            }, {
                field: "FLG_HISTORICO",
                title: "ACTIVO",
                template: "# if (FLG_HISTORICO == false) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/BandejaRPAS/Details?XID_REGISTRO_RPAS=#=XID_REGISTRO_RPAS#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='VER REGISTRO'><i class='fa fa-eye'></i></button> "
                    + "# if (FLG_HISTORICO == false) {# <button type='button' class='btn btn-danger btn-sm k-grid-power-off' data-toggle='tooltip' data-placement='bottom' title='INHABILITAR REGISTRO'><i class='fa fa-power-off'></i></button>#} #"
                    + "# if (FLG_ENTREGADO == true && FLG_HISTORICO == false) {# <button type='button' class='btn btn-primary btn-sm k-grid-envelope' data-toggle='tooltip' data-placement='bottom' title='ENVIAR CERTIFICADO'><i class='fa fa-envelope'></i></button>#} #"                ,
                width: 100
            }]   
    });
}
