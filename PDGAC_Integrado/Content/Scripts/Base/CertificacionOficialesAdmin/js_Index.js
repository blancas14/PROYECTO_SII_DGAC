$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        placeholder: "-- SELECCIONE --",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_RAP_CERTI_OFI").css("width", "100%").kendoDropDownList();

    $("#XID_CIUDAD").css("width", "100%").kendoComboBox({
        filter: "contains",
        placeholder: "-- SELECCIONE --",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CIUDAD",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_ESTADO_CERTI_OFI").css("width", "100%").kendoDropDownList();

    var start = $("#XFECHA_EXPEDICION_DESDE").css("width", "100%").kendoDatePicker({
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

    var end = $("#XFECHA_EXPEDICION_HASTA").css("width", "100%").kendoDatePicker({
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

    buildGridCertificacionOficiales();

    $("#frmSearchCertificacionOficiales").submit(function (e) {
        e.preventDefault();
        buildGridCertificacionOficiales();
    });

    $("#frmSearchCertificacionOficiales").on("reset", function (e) {
        e.preventDefault();
        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
        $("#COD_CERTIFICACION_OFICIALES").val("");
        $("#NOMBRE_COMPLETO").val("");
        $("#XID_RAP_CERTI_OFI").data("kendoDropDownList").value("");
        $("#XID_CIUDAD").data("kendoComboBox").value("");
        $("#XID_ESTADO_CERTI_OFI").data("kendoDropDownList").value("");
        $("#XFECHA_EXPEDICION_DESDE").data("kendoDatePicker").value("");
        $("#XFECHA_EXPEDICION_HASTA").data("kendoDatePicker").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridCertificacionOficiales();
    });
});

function buildGridCertificacionOficiales() {
    $("#gridCertificacionOficiales").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CertificacionOficialesAdmin/AjaxSearchCertificacionOficiales"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                    COD_CERTIFICACION_OFICIALES: $("#COD_CERTIFICACION_OFICIALES").val(),
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    XID_RAP_CERTI_OFI: $("#XID_RAP_CERTI_OFI").val(),
                    XID_CIUDAD: $("#XID_CIUDAD").val(),
                    XID_ESTADO_CERTI_OFI: $("#XID_ESTADO_CERTI_OFI").val(),
                    XFECHA_EXPEDICION_DESDE: $("#XFECHA_EXPEDICION_DESDE").val(),
                    XFECHA_EXPEDICION_HASTA: $("#XFECHA_EXPEDICION_HASTA").val(),
                    FLG_ESTADO: $("input[name=FLG_ESTADO]:checked").val(),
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
                    XID_CERTIFICACION_OFICIALES: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    ID_ESTADO_CERTI_OFI: { type: "number" },
                    DESC_RAP_CERTI_OFI: { type: "string" },
                    COD_CERTIFICACION_OFICIALES: { type: "string" },
                    XFECHA_EXPEDICION: { type: "string" },
                    XFECHA_VENCIMIENTO: { type: "string" },
                    DESC_ESTADO_CERTI_OFI: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCertificacionOficiales").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CERTIFICACION_OFICIALES",
                title: "XID_CERTIFICACION_OFICIALES",
                hidden: true
            }, {
                field: "COD_CERTIFICACION_OFICIALES",
                title: "CODIGO",
                width: 100
            }, {
                field: "RAZON_SOCIAL",
                title: "EMPRESA",
                width: 120
            }, {

                field: "DESC_RAP_CERTI_OFI",
                title: "RAP",
                width: 80
            }, {
                field: "DESC_CIUDAD",
                title: "ESTACIÓN",
                width: 80
            }, {
                field: "XFECHA_EXPEDICION",
                title: "FEC. EXPEDICIÓN",
                template: "#if(ID_ESTADO_CERTI_OFI == 2) {# #=XFECHA_EXPEDICION# #}#",
                width: 80
            }, {
                field: "DESC_ESTADO_CERTI_OFI",
                title: "TRÁMITE",
                width: 80
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: kendo.template($("#accionesTemplate").html()),
                width: 100
            }]
    });
}
