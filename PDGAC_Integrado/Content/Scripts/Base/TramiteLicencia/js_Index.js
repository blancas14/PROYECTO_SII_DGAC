$(function () {
    buildGridTramiteLicencia();

    $("#NOMBRE_COMPLETO").css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/TramiteLicencia/AjaxSelectPersonalAeronautico",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();

            $("#XID_PERSONAL_AERONAUTICO").val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_PERSONAL_AERONAUTICO").val(item.XID_PERSONAL_AERONAUTICO);
                }
            });

            !$("#XID_PERSONAL_AERONAUTICO").val() && this.value("");
        }
    });

    $("#ID_TIPO_TRAMITE_LICENCIA").css("width", "100%").kendoDropDownList();

    $("#XID_TIPO_LICENCIA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION_ESPANOL",
        dataValueField: "XID_TIPO_LICENCIA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_HABILITACION_LIC").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION_ESPANOL",
        dataValueField: "XID_TIPO_HABILITACION_LIC",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#ID_GRUPO_TRAMITE_LICENCIA").css("width", "100%").kendoDropDownList();

    $("#frmSearchTramiteLicencia").submit(function (e) {
        e.preventDefault();
        buildGridTramiteLicencia();
    });

    $("#frmSearchTramiteLicencia").on("reset", function (e) {
        e.preventDefault();
        $("#XID_PERSONAL_AERONAUTICO").val("");
        $("#NOMBRE_COMPLETO").data("kendoAutoComplete").value("");
        $("#ID_TIPO_TRAMITE_LICENCIA").data("kendoDropDownList").value("");
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
        $("#XID_TIPO_HABILITACION_LIC").data("kendoComboBox").value("");
        $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value("");
        $("#ID_GRUPO_TRAMITE_LICENCIA").data("kendoDropDownList").value("");
        $("#FLG_ESTADO_ACTIVO").prop("checked", true);
        buildGridTramiteLicencia();
    });
});

function buildGridTramiteLicencia() {
    $("#gridTramiteLicencia").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/TramiteLicencia/AjaxSearchTramiteLicencia"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val(),
                    ID_TIPO_TRAMITE_LICENCIA: $("#ID_TIPO_TRAMITE_LICENCIA").val(),
                    XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                    XID_TIPO_HABILITACION_LIC: $("#XID_TIPO_HABILITACION_LIC").val(),
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                    ID_GRUPO_TRAMITE_LICENCIA: $("#ID_GRUPO_TRAMITE_LICENCIA").val(),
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
                    XID_TRAMITE_LICENCIA: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    XID_LICENCIA: { type: "string" },
                    XID_TIPO_TRAMITE_LICENCIA: { type: "string" },
                    XID_HABILITACION_LIC: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "number" },
                    XID_GRUPO_TRAMITE_LICENCIA: { type: "number" },
                    XFECHA_ENTREGA: { type: "string" },
                    TIEMPO: { type: "number" },
                    FLG_TRAMITE_ONLINE: { type: "boolean" },
                    NOMBRE_COMPLETO: { type: "string" },
                    DESC_TIPO_LICENCIA: { type: "string" },
                    DESC_TIPO_TRAMITE_LICENCIA: { type: "string" },
                    DESC_TIPO_HABILITACION_LIC: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    DESC_GRUPO_TRAMITE_LICENCIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridTramiteLicencia").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_TRAMITE_LICENCIA",
                title: "XID_TRAMITE_LICENCIA",
                hidden: true
            }, {
                field: "XFECHA_ENTREGA",
                title: "FECHA",
                width: 60
            }, {

                field: "NOMBRE_COMPLETO",
                title: "APELLIDOS Y NOMBRES",
                width: 120
            }, {
                field: "DESC_TIPO_TRAMITE_LICENCIA",
                title: "TIPO DE TRÁMITE",
                width: 80
            }, {

                field: "DESC_TIPO_HABILITACION_LIC",
                title: "HABILITACIÓN",
                width: 80
            }, {
                field: "DESC_TIPO_LICENCIA",
                title: "LICENCIA",
                width: 80
            }, {
                field: "RAZON_SOCIAL",
                title: "PROCEDENCIA",
                width: 80
            }, {
                field: "TIEMPO",
                title: "TIEMPO",
                template: "#=TIEMPO# HORAS",
                width: 60
            }, {
                field: "DESC_GRUPO_TRAMITE_LICENCIA",
                title: "GRUPO",
                width: 60
            }, {
                field: "FLG_TRAMITE_ONLINE",
                title: "T/P",
                template: "# if (FLG_TRAMITE_ONLINE == true) {# WEB #} #",
                width: 60
            }, {
                field: "FLG_ESTADO",
                title: "ESTADO",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 60
            },
            {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/TramiteLicencia/Details?XID_TRAMITE_LICENCIA=#=XID_TRAMITE_LICENCIA#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='VER TRÁMITE'><i class='fa fa-eye'></i></button> "
                    + "<button type='button' data-url='/TramiteLicencia/TramiteLicencia?XID_TRAMITE_LICENCIA=#=XID_TRAMITE_LICENCIA#' class='btn btn-primary btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='EDITAR TRÁMITE'><i class='fa fa-pencil'></i></button>",
                width: 100
            }]
    });
}