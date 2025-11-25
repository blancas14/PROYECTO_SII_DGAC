$(function () {
    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_ANO").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_ANO",
        change: function (e) {
            if (this.select() == -1) {
                this.value("");
            }
            buildListViewTotal();
            buildChartNoExamenes();
            buildChartResultado();
            buildChartEscuela();
            buildChartCategoria();
        }
    });

    $("#XID_MES").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_MES",
        change: function (e) {
            if (this.select() == -1) {
                this.value("");
            }
            buildListViewTotal();
            buildChartNoExamenes();
            buildChartResultado();
            buildChartEscuela();
            buildChartCategoria()
        }
    });

    $("#XID_ESCUELA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        change: function (e) {
            if (this.select() == -1) {
                this.value("");
            }
            buildListViewTotal();
            buildChartNoExamenes();
            buildChartResultado();
            buildChartEscuela();
            buildChartCategoria()
        }
    });

    $("#XID_CATEGORIA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CATEGORIA_PVE",
        change: function (e) {
            if (this.select() == -1) {
                this.value("");
            }
            buildListViewTotal();
            buildChartNoExamenes();
            buildChartResultado();
            buildChartEscuela();
            buildChartCategoria()
        }
    });

    buildListViewTotal();
    buildChartNoExamenes();
    buildChartResultado();
    buildChartEscuela();
    buildChartCategoria()
    
    $("#frmSearchDashboardExamTeoricoPve").on("reset", function (e) {
        e.preventDefault();
        $("#XID_ANO").data("kendoComboBox").value("");
        $("#XID_MES").data("kendoComboBox").value("");
        $("#XID_ESCUELA").data("kendoComboBox").value("");
        $("#XID_CATEGORIA").data("kendoComboBox").value("");
        buildListViewTotal();
        buildChartNoExamenes();
        buildChartResultado();
        buildChartEscuela();
        buildChartCategoria()
    });
});

function buildListViewTotal() {
    $("#TOTAL_APROBADO").html("0");
    $("#TOTAL_DESAPROBADO").html("0");
    $("#TOTAL_EXAMEN_TEORICO").html("0");
    $("#TOTAL_USUARIO").html("0");
    $("#TOTAL_ESCUELA").html("0");

    var objData = {
        XID_ANO: $("#XID_ANO").val(),
        XID_MES: $("#XID_MES").val(),
        XID_ESCUELA: $("#XID_ESCUELA").val(),
        XID_CATEGORIA: $("#XID_CATEGORIA").val()
    };

    $.ajax({
        dataType: "json",
        url: "/PveDashboardExamTeorico/AjaxGetTotal",
        data: objData,
        success: function (data) {
            $("#TOTAL_APROBADO").html(data.TOTAL_APROBADO);
            $("#TOTAL_DESAPROBADO").html(data.TOTAL_DESAPROBADO);
            $("#TOTAL_EXAMEN_TEORICO").html(data.TOTAL_EXAMEN_TEORICO);
            $("#TOTAL_USUARIO").html(data.TOTAL_USUARIO);
            $("#TOTAL_ESCUELA").html(data.TOTAL_ESCUELA);
        }
    });

}

function buildChartNoExamenes() {
    $("#chartNoExamenes").html("");

    var objData = {
        XID_ANO: $("#XID_ANO").val(),
        XID_MES: $("#XID_MES").val(),
        XID_ESCUELA: $("#XID_ESCUELA").val(),
        XID_CATEGORIA: $("#XID_CATEGORIA").val()
    };

    $.ajax({
        dataType: "json",
        url: "/PveDashboardExamTeorico/AjaxSearchNoExamen",
        data: objData,
        success: function (data) {
            $("#chartNoExamenes").kendoChart({
                legend: {
                    position: "bottom"
                },
                seriesDefaults: {
                    type: "column",
                    stack: true
                },
                series: data,
                seriesColors: ["#198754", "#dc3545"],
                valueAxis: {
                    line: {
                        visible: false
                    }
                },
                categoryAxis: {
                    categories: ["Ene.", "Feb.", "Mar.", "Abr.", "May.", "Jun.", "Jul.", "Ago.", "Sep.", "Oct.", "Nov.", "Dic."],
                    majorGridLines: {
                        visible: false
                    }
                },
                tooltip: {
                    visible: true,
                    format: "{0}"
                }
            });
        }
    });
    
}

function buildChartResultado() {
    $("#chartResultado").html("");

    $("#chartResultado").kendoChart({
        dataSource: {
            transport: {
                read: {
                    dataType: "json",
                    url: "/PveDashboardExamTeorico/AjaxSearchResultado"
                },
                parameterMap: function (options, operation) {
                    return {
                        XID_ANO: $("#XID_ANO").val(),
                        XID_MES: $("#XID_MES").val(),
                        XID_ESCUELA: $("#XID_ESCUELA").val(),
                        XID_CATEGORIA: $("#XID_CATEGORIA").val()
                    };
                }
            }
        },
        legend: {
            position: "bottom",
        },
        seriesDefaults: {
            labels: {
                visible: true,
                background: "transparent",
                template: "#= category #: \n #= value#"
            }
        },
        series: [{
            type: "pie",
            field: "VALOR",
            categoryField: "DESCRIPCION",
            colorField: "COLOR",
            aggregate: "sum",
            startAngle: 150
        }],
        tooltip: {
            visible: true,
            format: "{0}"
        }
    });
}

function buildChartEscuela() {
    $("#chartEscuela").html("");

    $("#chartEscuela").kendoChart({
        dataSource: {
            transport: {
                read: {
                    dataType: "json",
                    url: "/PveDashboardExamTeorico/AjaxSearchEscuela"
                },
                parameterMap: function (options, operation) {
                    return {
                        XID_ANO: $("#XID_ANO").val(),
                        XID_MES: $("#XID_MES").val(),
                        XID_ESCUELA: $("#XID_ESCUELA").val(),
                        XID_CATEGORIA: $("#XID_CATEGORIA").val()
                    };
                }
            }
        },
        title: {
            text: "N° de Examenes",
            position: "bottom"
        },
        legend: {
            visible: false
        },
        seriesDefaults: {
            type: "funnel",
            dynamicSlope: true,
            dynamicHeight: false,
            labels: {
                visible: true,
                template: "#= value #"
            }
        },
        series: [{
            field: "VALOR",
            categoryField: "DESCRIPCION",
            segmentSpacing: 2
        }],
        tooltip: {
            visible: true,
            template: "#= category #"
        }
    });
}

function buildChartCategoria() {
    $("#chartCategoria").html("");

    var objData = {
        XID_ANO: $("#XID_ANO").val(),
        XID_MES: $("#XID_MES").val(),
        XID_ESCUELA: $("#XID_ESCUELA").val(),
        XID_CATEGORIA: $("#XID_CATEGORIA").val()
    };

    $("#chartCategoria").kendoChart({
        dataSource: {
            transport: {
                read: {
                    dataType: "json",
                    url: "/PveDashboardExamTeorico/AjaxSearchCategoria"
                },
                parameterMap: function (options, operation) {
                    return {
                        XID_ANO: $("#XID_ANO").val(),
                        XID_MES: $("#XID_MES").val(),
                        XID_ESCUELA: $("#XID_ESCUELA").val(),
                        XID_CATEGORIA: $("#XID_CATEGORIA").val()
                    };
                }
            }
        },
        legend: {
            position: "top"
        },
        seriesDefaults: {
            type: "column",
            stack: true
        },
        series: [
            {
                field: "APROBADO",
                categoryField: "CATEGORIA",
                name: "APROBADO"
            },
            {
                field: "DESAPROBADO",
                categoryField: "CATEGORIA",
                name: "DESAPROBADO"
            }
        ],
        seriesColors: ["#198754", "#dc3545"],
        valueAxis: {
            labels: {
                format: "N0"
            },
            line: {
                visible: false
            }
        },
        categoryAxis: {
            labels: {
                rotation: -90
            },
            majorGridLines: {
                visible: false
            }
        },
        tooltip: {
            visible: true,
            format: "{0}",
            template: "#= dataItem.DESC_CATEGORIA #: #= value #"
        }
    });
}