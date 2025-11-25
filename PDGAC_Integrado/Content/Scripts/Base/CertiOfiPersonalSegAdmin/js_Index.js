$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildGridCertiOfiPersonalSeg();

    $("#frmSearchCertiOfiPersonalSeg").submit(function (e) {
        e.preventDefault();
        buildGridCertiOfiPersonalSeg();
    });

    $("#frmSearchCertiOfiPersonalSeg").on("reset", function (e) {
        e.preventDefault();
        $("#NOMBRE_COMPLETO").val("");
        $("#NUMERO_DOCUMENTO").val("");
        $("#FLG_VIGENTE").prop("checked", true);
        buildGridCertiOfiPersonalSeg();
    });
});

function buildGridCertiOfiPersonalSeg() {
    $("#gridCertiOfiPersonalSeg").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/CertiOfiPersonalSegAdmin/AjaxSearchCertiOfiPersonalSeg"
            },
            parameterMap: function (options, operation) {
                return {
                    XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                    NOMBRE_COMPLETO: $("#NOMBRE_COMPLETO").val(),
                    NUMERO_DOCUMENTO: $("#NUMERO_DOCUMENTO").val(),
                    FLG_VIGENTE: $("input[name=FLG_VIGENTE]:checked").val(),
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
                    XID_CERTI_OFI_PERSONAL_SEG: { type: "string" },
                    XID_CERTIFICACION_OFICIALES: { type: "string" },
                    ID_TIPO_DOCUMENTO: { type: "number" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDO_PATERNO: { type: "string" },
                    APELLIDO_MATERNO: { type: "string" },
                    FLG_REVOCADO: { type: "boolean" },
                    FLG_RENOVACION: { type: "boolean" },
                    DESC_TIPO_DOCUMENTO: { type: "string" },
                    FLG_VIGENTE: { type: "boolean" },
                    RAZON_SOCIAL: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridCertiOfiPersonalSeg").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        resizable: true,
        columns: [
            {
                field: "XID_CERTI_OFI_PERSONAL_SEG",
                title: "XID_CERTI_OFI_PERSONAL_SEG",
                hidden: true
            }, {

                field: "DESC_TIPO_DOCUMENTO",
                title: "TIP. DOC.",
                width: 80
            }, {

                field: "NUMERO_DOCUMENTO",
                title: "N° DOC.",
                width: 80
            }, {
                field: "NOMBRES",
                title: "NOBRE COMPLETO",
                template: "#=APELLIDO_PATERNO# #=APELLIDO_MATERNO# #=NOMBRES#",
                width: 150
            }, {
                field: "FLG_RENOVACION",
                title: "RENOVACIÓN",
                template: "# if (FLG_RENOVACION == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            }, {
                field: "FLG_REVOCADO",
                title: "REVOCADO",
                template: "# if (FLG_REVOCADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 80
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<button type='button' data-url='/CertiOfiPersonalSegAdmin/CertiOfi?XID_CERTIFICACION_OFICIALES=#=XID_CERTIFICACION_OFICIALES#&XID_PERSONA_JURIDICA=#=XID_PERSONA_JURIDICA#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='VER CERTIFICACIÓN'><i class='fa fa-eye'></i></button> " +
                    "# if (FLG_VIGENTE) {# <button type='button' data-url='/CertiOfiPersonalSegAdmin/CertiOfiPersonalSeg?XID_CERTI_OFI_PERSONAL_SEG=#=XID_CERTI_OFI_PERSONAL_SEG#&XID_PERSONA_JURIDICA=#=XID_PERSONA_JURIDICA#' class='btn btn-danger btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='REVOCAR PERSONAL DE SEGURIDAD'><i class='fa fa-trash'></i></button> #} # ",
                width: 100
            }]   
    });
}
