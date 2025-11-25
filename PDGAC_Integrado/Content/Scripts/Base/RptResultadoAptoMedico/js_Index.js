$(function () {
    $('[data-toggle="tooltip"]').tooltip();
    $("#TXT_FECHA_INI").css("width", "100%").kendoDatePicker();
    $("#TXT_FECHA_FIN").css("width", "100%").kendoDatePicker();

    buildgridResultadoAptoMedico();

    $("#frmRptResultadoAptoMedico").submit(function (e) {
        e.preventDefault();
        if (validDatos()) {
            if (validFecha()) {
                buildgridResultadoAptoMedico();
            }
        }   
    });

    $("#gridResultadoAptoMedico").on("click", ".k-grid-VisualizarRptResultadoAptoMedico", function (e) {
        e.preventDefault();

        var grid = $("#gridResultadoAptoMedico").data("kendoGrid");
        var oGenmRptResultadoAptoMedico = grid.dataItem($(e.currentTarget).closest("tr")); 

        modalAjaxReporte("/RptResultadoAptoMedico/VisualizarReporte", { XID_RPT_RESULT_APTO_MEDICO: oGenmRptResultadoAptoMedico.XID_RPT_RESULT_APTO_MEDICO });
    });

    $("#gridResultadoAptoMedico").on("click", ".k-grid-DescargarRptResultadoAptoMedico", function (e) {
        e.preventDefault();

        var grid = $("#gridResultadoAptoMedico").data("kendoGrid");
        var oGenmRptResultadoAptoMedico = grid.dataItem($(e.currentTarget).closest("tr"));

        var strRuta = "/RptResultadoAptoMedico/DescargarReporte?";
        strRuta += "XID_RPT_RESULT_APTO_MEDICO=" + oGenmRptResultadoAptoMedico.XID_RPT_RESULT_APTO_MEDICO + "&APELLIDOS=" + oGenmRptResultadoAptoMedico.APELLIDOS + "&NOMBRES=" + oGenmRptResultadoAptoMedico.NOMBRES + "&FECHA=" + oGenmRptResultadoAptoMedico.FECHA;
        window.open(strRuta);
    });
});

function buildgridResultadoAptoMedico() {
    $("#gridResultadoAptoMedico").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/RptResultadoAptoMedico/AjaxSearchAptoMedico"
            },
            parameterMap: function (options, operation) {
                return {
                    APELLIDOS: $("#APELLIDOS").val(),
                    NOMBRES: $("#NOMBRES").val(),
                    FECHA: $("#FECHA").val(),
                    IN_FECHA_INICIO: $('#TXT_FECHA_INI').val(),
                    IN_FECHA_FIN: $('#TXT_FECHA_FIN').val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "AptoMedico",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_RPT_RESULT_APTO_MEDICO: { type: "string" },
                    APELLIDOS: { type: "string" },
                    NOMBRES: { type: "string" },
                    FECHA: { type: "string" },
                    APTITUD_FINAL: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridResultadoAptoMedico").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        columns: [
            {
                field: "XID_RPT_RESULT_APTO_MEDICO",
                title: "XID_RPT_RESULT_APTO_MEDICO",
                hidden: true
            }, {
                field: "APELLIDOS",
                title: "APELLIDOS",
                flex: 1
            }, {
                field: "NOMBRES",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "FECHA",
                title: "FECHA",
                width: 100
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<a class='btn btn-default btn-xs k-grid-VisualizarRptResultadoAptoMedico data-toggle='tooltip' data-placement='bottom' title='Visualizar evaluación'><i class='fa fa-file-text-o'></i></a> " + 
                            "<a class='btn btn-default btn-xs k-grid-DescargarRptResultadoAptoMedico data-toggle='tooltip' data-placement='bottom' title='Descargar evaluación'><i class='fa fa-download'></i></a> ",
                width: 100
            }]   
    });
}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_FECHA_INI").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#TXT_FECHA_INI").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_INI": [{ ErrorMessage: "Debe ingresar una fecha de expedición inicial valida" }] })
    }
    if ($("#TXT_FECHA_FIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#TXT_FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha expedición final valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede realizar la búsqueda</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#TXT_FECHA_INI").data("kendoDatePicker").value() > $("#TXT_FECHA_FIN").data("kendoDatePicker").value()) {
        flg = false;
        $("#TXT_FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "TXT_FECHA_FIN": [{ ErrorMessage: "La fecha de expedición inicial no dene ser menor que la fecha expedición inicial" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede realizar la búsqueda</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}
